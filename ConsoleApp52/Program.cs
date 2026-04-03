using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Stack<string> actionHistory = new Stack<string>();

        //push is used to add an item to the top of the stack
        actionHistory.Push("Move Forward");
        actionHistory.Push("Open Chest");
        actionHistory.Push("Drink Potion");

     
        Console.WriteLine("Undoing Actions...\n");

        //pop is used to remove and return the item at the top of the stack
        while (actionHistory.Count > 0)
        {
            string action = actionHistory.Pop();
            Console.WriteLine(action + " undone");
        }
    }
}