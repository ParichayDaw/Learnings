namespace Prac.PracQuestions;


class LinikedListHackerRank
{
    static void printLinkedList(SinglyLinkedListNode head)
    {
        while (head.next != null)
        {
            Console.WriteLine(head.data);
            head = head.next;
        }
        Console.WriteLine(head.data);
    }   // travesring through linked list 

    static SinglyLinkedListNode insertNodeAtTail(SinglyLinkedListNode head, int data)
    {
        SinglyLinkedListNode newNode = new SinglyLinkedListNode(data);

        if (head == null)
        {
            return newNode;
        }

        SinglyLinkedListNode current = head;
        while (current.next != null)
        {
            current = current.next;
        }

        current.next = newNode;
        return head;
    }   // add at the tail

    static SinglyLinkedListNode insertNodeAtHead(SinglyLinkedListNode llist, int data)
    {
        SinglyLinkedListNode newHead = new SinglyLinkedListNode(data);
        newHead.next = llist;
        return newHead;
    }   // add at head

    static SinglyLinkedListNode insertNodeAtPosition(SinglyLinkedListNode llist, int data, int position)
    {
        SinglyLinkedListNode newNode = new SinglyLinkedListNode(data);
        SinglyLinkedListNode pos = llist;
        for (int i = 0; i < position - 1; i++)
        {
            pos = pos.next;
        }
        newNode.next = pos.next;
        pos.next = newNode;
        return llist;
    }   // add at position x

    public static SinglyLinkedListNode deleteNode(SinglyLinkedListNode llist, int position)
    {
        if (position == 0)
        {
            return llist.next;
        }
        SinglyLinkedListNode curr = llist;
        for (int i = 0; i < position - 1; i++)
        {
            curr = curr.next;
        }
        curr.next = curr.next.next;
        return llist;
    }       // delete node from position

}
class SinglyLinkedListNode
{
    public int data;
    public SinglyLinkedListNode next;

    public SinglyLinkedListNode(int nodeData)
    {
        this.data = nodeData;
        this.next = null;
    }
}