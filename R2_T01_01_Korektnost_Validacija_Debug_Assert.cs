// https://learn.microsoft.com/en-us/visualstudio/debugger/assertions-in-managed-code?view=vs-2022&tabs=csharp
// https://www.petlja.org/sr-Latn-RS/biblioteka/r/problemi/Zbirka-stara/sat
// https://test.petlja.org/sr-Latn-RS/biblioteka/r/Zbirka3/sat

using System;
using System.Diagnostics;

class R2_T01_01_Korektnost_Validacija_Debug_Assert
{
    static void Main()
    {
        int ocena = int.Parse(Console.ReadLine());
        Debug.Assert(1 <= ocena && ocena <= 5);
        Trace.Assert(1 <= ocena && ocena <= 5);
        Console.WriteLine(ocena);
    }
}
