Module Module1
    Dim number As Integer = 25

    Sub Main()
        While number >= 0
            Console.WriteLine(number)
            number = number - 1

        End While

        Console.WriteLine("End of program.")
        Console.WriteLine("Press any key to exit...")
        Console.ReadKey()

    End Sub

End Module
