using System.Diagnostics.Contracts;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSatTue_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Question

            #region Q1 Abstraction

            // a] It means hiding complex implementation details
            //    and showing only the essential features of an object.
            //    It focuses on what an object does, rather than how it does it.

            // b] 1. Reduces Complexity: Hides complex implementation details.
            //    2. Improves Security: Hides internal implementation and exposes only necessary operations.
            //    3. Improves Maintainability: Allows implementation details to change without affecting the code that uses the object.
            //    4. Promotes Reusability: Provides clear contracts that different classes can implement in their own ways.

            #endregion

            #region Q2 Abstract Classes vs. Interfaces

            // a]  An Abstract Class is a class that cannot be instantiated directly.
            //     It can contain abstract methods (without implementation),
            //     concrete methods (with implementation), fields, properties, and constructors.
            //     An Interface defines a contract that a class must follow.
            //     It specifies members that implementing classes must provide.

            // b]  We choose an Interface when unrelated classes need to share the same behavior
            //     or contract without sharing a common base class.

            // c]  No,C# does not support multiple class inheritance,
            //     but a class can implement multiple interfaces.

            #endregion

            #endregion





        }
    }
}
