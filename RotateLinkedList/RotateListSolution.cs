namespace RotateLinkedList
{
    internal class RotateListSolution
    {
        public ListNode RotateRight(ListNode head, int k)
        {
            
            Lisanedar(new List<int>(), k, head, 0);
            return head;
        }

        public int Lisanedar(List<int> values, int k, ListNode curr,int index)
        {
            if(curr == null)
            {
                k = k % index;
                return index - k-1;

            }
            values.Add(curr.val);
            index++;
            int x = Lisanedar(values, k, curr.next, index);
           
            curr.val = values[x];
            values.RemoveAt(x);
            x--;
            if (x < 0)
            {
                x = values.Count - 1;
            }

            return x;

        }

        public class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int val = 0, ListNode next = null)
            {
                this.val = val;
                this.next = next;
            }
        }
    }
}
