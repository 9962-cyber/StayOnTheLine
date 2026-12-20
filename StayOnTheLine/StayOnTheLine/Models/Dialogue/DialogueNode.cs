using System;
using System.Collections.Generic;

namespace StayOnTheLine.Models.Dialogue
{
    public sealed class DialogueNode
    {
        public const string DefaultPrompt = "SELECT A RESPONSE BEFORE SENDING";

        private readonly List<ChatMessage> _messages;
        private readonly List<DialogueChoice> _choices = new();

        public string Id { get; }
        public IReadOnlyList<ChatMessage> Messages => _messages;
        public IReadOnlyList<DialogueChoice> Choices => _choices;
        public string? NextNodeId { get; private set; }
        public PlayerAction? Action { get; private set; }
        public string ChoicePrompt { get; private set; } = DefaultPrompt;

        public bool ChoicesInRoom { get; private set; }

        public bool IsEnding => NextNodeId == null && Action == null && _choices.Count == 0;

        public DialogueNode(string id, params ChatMessage[] messages)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Node id is required.", nameof(id));
            Id = id;
            _messages = new List<ChatMessage>(messages);
        }

        public DialogueNode Choice(string text, string targetNodeId, ChatMessage? reply = null, string? evidenceFlag = null)
        {
            EnsureNoExit(allowChoices: true);
            _choices.Add(new DialogueChoice(text, targetNodeId) { Reply = reply, EvidenceFlag = evidenceFlag });
            return this;
        }

        public DialogueNode Then(string nextNodeId)
        {
            EnsureNoExit(allowChoices: false);
            NextNodeId = nextNodeId;
            return this;
        }

        public DialogueNode Requires(PlayerAction action)
        {
            EnsureNoExit(allowChoices: false);
            Action = action ?? throw new ArgumentNullException(nameof(action));
            return this;
        }

        public DialogueNode Prompt(string prompt)
        {
            ChoicePrompt = prompt;
            return this;
        }

        public DialogueNode InRoom()
        {
            ChoicesInRoom = true;
            return this;
        }

        public IEnumerable<string> Targets()
        {
            foreach (var c in _choices) yield return c.TargetNodeId;
            if (NextNodeId != null) yield return NextNodeId;
            if (Action != null) yield return Action.TargetNodeId;
        }

        private void EnsureNoExit(bool allowChoices)
        {
            bool hasOther = NextNodeId != null || Action != null || (!allowChoices && _choices.Count > 0);
            if (hasOther)
                throw new InvalidOperationException($"Node '{Id}' can only have one kind of exit (choices, action or next).");
        }
    }
}
