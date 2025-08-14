using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.Nodes
{

    public class Node : AuditableApplicationAggregateRoot<Node, int>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;

        private Node()
        {
        }

        public Node(int id, string code, string title, NodeType type, bool isActive)
        {
            Id = id;
            Code = code;
            Title = title;
            Type = type;
            IsActive = isActive;

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public NodeType Type { get; private set; }
        public bool IsActive { get; private set; }

        public void Update(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }

    public enum NodeType 
    {
        CashDesk,
        BankAccount,
        Pos,
        Party,
        CostCenter
    }
}
