Imports System
Imports System.ComponentModel.Design
Imports System.Diagnostics
Imports System.IO
Imports System.Reflection
Imports System.Security.Cryptography

Module Program
    Public what As String
    Public proc As New ProcessStartInfo()
    Public proc2 As New ProcessStartInfo()
    Public path As String
    Public whattobuild As String
    Function ReadLineButWithoutQuotes() As String
        Return Console.ReadLine().Replace("""", "")
    End Function
    Sub Main()
        If (Directory.Exists($"{AppContext.BaseDirectory}Decompiled") = False) Then
            Directory.CreateDirectory($"{AppContext.BaseDirectory}Decompiled")
        End If
        If (Directory.Exists($"{AppContext.BaseDirectory}Recompiled") = False) Then
            Directory.CreateDirectory($"{AppContext.BaseDirectory}Recompiled")
        End If
        Console.Write("option (d[decompile]/b[build] >> ")
        what = Console.ReadLine()
        If (what = "d") Then
            Console.Write(Environment.NewLine & "apkpath >> ")
            path = ReadLineButWithoutQuotes()
        Else
            Console.Write(Environment.NewLine & "folder to build >> ")
            whattobuild = ReadLineButWithoutQuotes()
        End If

        If (what = "b") Then
            Dim apkName As String = IO.Path.GetFileName(whattobuild)
            Dim path2 As String = IO.Path.Combine(AppContext.BaseDirectory, "Recompiled", apkName + ".apk")

            Console.Write(Environment.NewLine & "Building! Starting nowingtonathy" & Environment.NewLine)
            proc.FileName = "java"
            proc.Arguments = $"-jar {AppContext.BaseDirectory}apktool_2.11.1.jar b -o ""{path2}"" ""{whattobuild}"""
            proc.UseShellExecute = False
            proc.RedirectStandardOutput = True
            proc.RedirectStandardError = True
            proc.CreateNoWindow = True

            Dim procinst As Process = Process.Start(proc)

            AddHandler procinst.OutputDataReceived, Sub(s, e)
                                                        If e.Data IsNot Nothing Then Console.WriteLine(e.Data)
                                                    End Sub
            AddHandler procinst.ErrorDataReceived, Sub(s, e)
                                                       If e.Data IsNot Nothing Then Console.WriteLine(e.Data)
                                                   End Sub
            procinst.BeginOutputReadLine()
            procinst.BeginErrorReadLine()
            procinst.WaitForExit()
            Console.Write(Environment.NewLine & "Signing apk nowington!!!!" & Environment.NewLine)
            proc2.FileName = "java"
            proc2.Arguments = $"-jar {AppContext.BaseDirectory}uber-apk-signer.jar --apks ""{AppContext.BaseDirectory}Recompiled"""
            proc2.UseShellExecute = False
            proc2.RedirectStandardOutput = True
            proc2.RedirectStandardError = True
            proc2.CreateNoWindow = True
            Dim procinst2 As Process = Process.Start(proc2)
            AddHandler procinst.OutputDataReceived, Sub(s, e)
                                                        If e.Data IsNot Nothing Then Console.WriteLine(e.Data)
                                                    End Sub
            AddHandler procinst.ErrorDataReceived, Sub(s, e)
                                                       If e.Data IsNot Nothing Then Console.WriteLine(e.Data)
                                                   End Sub
            procinst2.BeginErrorReadLine()
            procinst2.BeginOutputReadLine()
            procinst2.WaitForExit()

            File.Delete(path2)
            File.Delete(path2.Replace(".apk", "-aligned-debugSigned.apk.idsig"))
            File.Move(path2.Replace(".apk", "-aligned-debugSigned.apk"), path2)
        End If

        If (what = "d") Then
            Dim path2 As String = $"{AppContext.BaseDirectory}Decompiled\{IO.Path.GetFileName(path).Replace(".apk", "")}"
            If (Directory.Exists(path2) = False) Then
                Directory.CreateDirectory(path2)
            End If
            Console.Write(Environment.NewLine & "Decompiling! Starting nowingtonathy" & Environment.NewLine)
            proc.FileName = "java"
            proc.Arguments = $"-jar {AppContext.BaseDirectory}apktool_2.11.1.jar d -f -o ""{path2}"" ""{path}"""
            proc.UseShellExecute = False
            proc.RedirectStandardOutput = True
            proc.RedirectStandardError = True
            proc.CreateNoWindow = True

            Dim procinst As Process = Process.Start(proc)

            AddHandler procinst.OutputDataReceived, Sub(s, e)
                                                        If e.Data IsNot Nothing Then Console.WriteLine(e.Data)
                                                    End Sub
            AddHandler procinst.ErrorDataReceived, Sub(s, e)
                                                       If e.Data IsNot Nothing Then Console.WriteLine(e.Data)
                                                   End Sub
            procinst.BeginOutputReadLine()
            procinst.BeginErrorReadLine()
            procinst.WaitForExit()
        End If
    End Sub
End Module