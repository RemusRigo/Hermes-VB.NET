Imports System.IO
Imports System.Runtime
Imports System.Security.Cryptography.Xml
Imports System.Windows.Forms.VisualStyles
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Microsoft.VisualBasic.Logging

Public Class frmHermes

   Dim grp As ListViewGroup = Nothing
   Dim basePath As String = Application.StartupPath
   Private pbLoad As rrProgressBar

   '-----------------------------------------------------------------------------------------------
   ' Add ListView Group
   Private Sub LV_AddGroup(name As String)
      grp = New ListViewGroup(name)
      lvHermes.Groups.Add(grp)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Add ListView item
   Private Sub LV_AddItem(name As String, isChecked As Boolean)
      Dim item As New ListViewItem(name)
      item.SubItems.Add("")
      item.SubItems.Add("")
      item.Checked = isChecked
      item.Tag = 0
      item.Group = grp
      lvHermes.Items.Add(item)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Build Options
   Public Sub BuildOptions()
      lvHermes.BeginUpdate()
      lvHermes.Items.Clear()
      lvHermes.Groups.Clear()

      LV_AddGroup("File System")
      LV_AddItem("", True)

      LV_AddGroup("Registry")
      LV_AddItem("Current User: Shell Folders", True)

      LV_AddGroup("Utilities")
      LV_AddItem("ipconfig", True)
      LV_AddItem("msinfo32", True)

      lvHermes.AutoResizeColumn(0, ColumnHeaderAutoResizeStyle.ColumnContent)
      lvHermes.EndUpdate()
   End Sub

   Private Async Function ProcessActions(itemsToProcess As List(Of ListViewItem)) As Task
      Dim fsPath As String = ""
      Dim regPath As String = ""
      Dim utilitiesPath As String = ""
      Dim collectionPath As String = Path.Combine(basePath, "Data Collection")

      collectionPath = Path.Combine(collectionPath, DateTime.Now.ToString("yyyy-MM-dd") & " " & Environment.MachineName)
      fsPath = Path.Combine(collectionPath, "File System")
      If Not Directory.Exists(fsPath) Then
         Directory.CreateDirectory(fsPath)
      End If
      regPath = Path.Combine(collectionPath, "Registry")
      If Not Directory.Exists(regPath) Then
         Directory.CreateDirectory(regPath)
      End If
      utilitiesPath = Path.Combine(collectionPath, "Utilities")
      If Not Directory.Exists(utilitiesPath) Then
         Directory.CreateDirectory(utilitiesPath)
      End If

      Dim runningTasks As New List(Of Task)()

      '............................................................................................
      ' always use cmd /c with > because redirection is handled by the shell, not the process being executed.
      '............................................................................................

      For Each item As ListViewItem In itemsToProcess
         Dim grp = item.Group
         If grp Is Nothing Then Continue For

         item.SubItems(1).Text = "Processing..."
         lvHermes.Refresh()

         Dim t As Task = ProcessSingleAction(item, grp, utilitiesPath)
         runningTasks.Add(t)
         Await Task.Delay(2000) ' stagger: wait a couple seconds before starting the next one
      Next
      Await Task.WhenAll(runningTasks)
   End Function

   Private Async Function ProcessSingleAction(item As ListViewItem, grp As ListViewGroup, utilitiesPath As String) As Task
      Select Case grp.Header

         Case "File System"
            Select Case item.Text

               Case ""

            End Select

         Case "Registry"
            Select Case item.Text

               Case "Current User: Shell Folders"



            End Select
            '--------------------------------------------------------------------------------------
         Case "Utilities"
            Select Case item.Text

               Case "ipconfig"
                  Try

                     Dim workPath As String = Path.Combine(utilitiesPath, "ipconfig")
                     If Not Directory.Exists(workPath) Then
                        Directory.CreateDirectory(workPath)
                     End If
                     Await Task.Run(Sub()
                                       Dim psi As New ProcessStartInfo()
                                       psi.FileName = "cmd.exe"
                                       psi.Arguments = "/c ipconfig /all > """ & Path.Combine(workPath, "all.txt") & """"
                                       psi.CreateNoWindow = True
                                       psi.UseShellExecute = False
                                       psi.WindowStyle = ProcessWindowStyle.Hidden
                                       Using p As Process = Process.Start(psi)
                                          p.WaitForExit()
                                       End Using
                                    End Sub)
                  Catch ex As Exception
                     'Console.WriteLine("Error: " & ex.Message)
                  End Try
                  pbLoad.Value += 1

               Case "msinfo32"
                  Try
                     'item.SubItems(1).Text = "Processing..."
                     'lvHermes.Refresh()
                     Await Task.Run(Sub()
                                       Dim psi As New ProcessStartInfo()
                                       psi.FileName = "msinfo32.exe"
                                       psi.Arguments = "/report """ & Path.Combine(utilitiesPath, "msinfo32.txt") & """"
                                       psi.CreateNoWindow = True
                                       psi.UseShellExecute = False
                                       psi.WindowStyle = ProcessWindowStyle.Hidden
                                       Using p As Process = Process.Start(psi)
                                          p.WaitForExit()
                                       End Using
                                    End Sub)
                  Catch ex As Exception
                     'Console.WriteLine("Error: " & ex.Message)
                  End Try
                  'item.SubItems(1).Text = "Done"
                  'lvHermes.Refresh()

            End Select

      End Select
      item.SubItems(1).Text = "Done"
      lvHermes.Refresh()
      pbLoad.Value += 1
   End Function

   Private Sub frmHermes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      pbLoad = New rrProgressBar()
      pbLoad.Dock = DockStyle.None
      pbLoad.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
      pbLoad.Location = New Point(3, Me.ClientSize.Height - pbLoad.Height - 5)
      pbLoad.Size = New Size(Me.ClientSize.Width - btnCollect.Width - 10, 20)
      Me.Controls.Add(pbLoad)

      BuildOptions()
   End Sub

   Private Async Sub btnCollect_Click(sender As Object, e As EventArgs) Handles btnCollect.Click
      Dim itemsToProcess As New List(Of ListViewItem)()

      For Each item As ListViewItem In lvHermes.Items
         If item.Checked AndAlso item.Group IsNot Nothing Then
            itemsToProcess.Add(item)
         End If
      Next

      pbLoad.Value = 0
      pbLoad.Maximum = itemsToProcess.Count
      btnCollect.Enabled = False

      Try
         Await ProcessActions(itemsToProcess)
      Finally
         btnCollect.Enabled = True
      End Try
   End Sub

End Class
