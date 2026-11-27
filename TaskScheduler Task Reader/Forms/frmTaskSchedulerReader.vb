'--------------------------------------------------------------------------------------------------
' Task Scheduler Reader: frmTaskSchedulerReader.vb
'    © 2026 Remus Rigo
'       v1.0.20261127
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports TaskSchedulerTaskReader.API

Public Class frmTaskSchedulerReader

   Private tasksPath As String
   Private Const SYSMENU_ABOUT_ID As UInteger = &H3F0   ' low 4 bits must be 0 (Windows uses them internally)

   '===============================================================================================
   Protected Overrides Sub OnHandleCreated(e As EventArgs)
      MyBase.OnHandleCreated(e)
      Dim hSysMenu As IntPtr = GetSystemMenu(Me.Handle, False)
      AppendMenu(hSysMenu, MF_SEPARATOR, 0, String.Empty)
      AppendMenu(hSysMenu, MF_STRING, SYSMENU_ABOUT_ID, "About...")
   End Sub

   '===============================================================================================
   Protected Overrides Sub WndProc(ByRef m As Message)
      MyBase.WndProc(m)
      If m.Msg = WM_SYSCOMMAND Then
         ' mask off the low 4 bits of wParam before comparing (see WM_SYSCOMMAND docs)
         If (m.WParam.ToInt64() And &HFFF0L) = SYSMENU_ABOUT_ID Then
            ' own instance, disposed after closing; owned by this form so it centres on it and stays on top of it
            Using f As New frmAbout()
               f.ShowDialog(Me)
            End Using
         End If
      End If
   End Sub

   '===============================================================================================
   Private Sub LV_AddItem(name As String, value As String)
      Dim li As New ListViewItem(name)
      li.SubItems.Add(value)
      lvDetails.Items.Add(li)
   End Sub

   '===============================================================================================
   Private Sub frmTaskReader_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Me.Text = appTitle

      lvTasks.View = View.Details
      lvTasks.FullRowSelect = True
      lvTasks.ShowItemToolTips = True                ' hover a red row to see why it failed to parse
      lvTasks.Columns.Add("Task", 220)
      lvTasks.Columns.Add("Folder", 260)
      lvTasks.Columns.Add("Author", 150)
      lvTasks.Columns.Add("Enabled", 70)
      lvTasks.Columns.Add("Run As", 150)

      lvDetails.View = View.Details
      lvDetails.FullRowSelect = True
      lvDetails.Columns.Add("Property", 160)
      lvDetails.Columns.Add("Value", 420)

      txtBoxPath.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "Tasks")
   End Sub

   '===============================================================================================
   Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
      Using dlgFolderBrowser As New FolderBrowserDialog
         If Directory.Exists(txtBoxPath.Text) Then dlgFolderBrowser.SelectedPath = txtBoxPath.Text
         If dlgFolderBrowser.ShowDialog = DialogResult.OK Then
            txtBoxPath.Text = dlgFolderBrowser.SelectedPath
         End If
      End Using
   End Sub

   '===============================================================================================
   Private Sub btnScan_Click(sender As Object, e As EventArgs) Handles btnScan.Click
      lvTasks.Items.Clear()
      lvDetails.Items.Clear()

      If Not Directory.Exists(txtBoxPath.Text) Then
         MessageBox.Show("Folder not found:" & vbCrLf & txtBoxPath.Text, appTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
         Exit Sub
      End If

      tasksPath = txtBoxPath.Text

      Try
         Directory.GetFiles(tasksPath)
      Catch ex As UnauthorizedAccessException
         MessageBox.Show("Access to '" & tasksPath & "' was denied." & vbCrLf & vbCrLf &
                          "This folder can only be listed by an elevated (Administrator) process. Re-launch TSJob as Administrator to see all scheduled tasks.",
                          appTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
         Exit Sub
      End Try

      Dim scanErrors As New List(Of String)
      Dim files = parseTaskXml.SafeEnumerateFiles(tasksPath, scanErrors)

      For Each f In files
         Dim item As New ListViewItem(Path.GetFileName(f))
         item.Name = f                                             ' full file path, used by the details pane
         Dim folder As String = Path.GetDirectoryName("\" & Path.GetRelativePath(tasksPath, f))

         Try
            Dim task = parseTaskXml.ReadTask(f, tasksPath)
            item.SubItems.Add(folder)
            item.SubItems.Add(task.Author)
            item.SubItems.Add(If(task.Enabled, "Yes", "No"))
            item.SubItems.Add(task.PrincipalId)
            item.Tag = task
         Catch ex As Exception
            item.SubItems.Add(folder)                               ' the folder is still known
            item.SubItems.Add("")                                   ' Author
            item.SubItems.Add("")                                   ' Enabled
            item.SubItems.Add("")                                   ' Run As
            item.ForeColor = Color.Firebrick                        ' failed rows stand out
            item.ToolTipText = "Parse error: " & ex.Message         ' hover shows the reason
            item.Tag = ex                                           ' the details pane shows the full error
         End Try
         lvTasks.Items.Add(item)
      Next

      lvTasks.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent)

      If files.Count = 0 AndAlso scanErrors.Count > 0 Then
         Dim preview = String.Join(vbCrLf, scanErrors.Take(15))
         Dim more = If(scanErrors.Count > 15, vbCrLf & $"... and {scanErrors.Count - 15} more", "")
         MessageBox.Show($"No tasks were found, but {scanErrors.Count} folder(s) could not be scanned:" & vbCrLf & vbCrLf & preview & more,
                          appTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
      End If
   End Sub

   '===============================================================================================
   Private Sub lvTasks_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvTasks.SelectedIndexChanged
      lvDetails.Items.Clear()
      If lvTasks.SelectedItems.Count = 0 Then Exit Sub
      Dim sel As ListViewItem = lvTasks.SelectedItems(0)

      ' task file that could not be parsed: show the error instead of an empty pane
      Dim err = TryCast(sel.Tag, Exception)
      If err IsNot Nothing Then
         LV_AddItem("File", sel.Name)
         LV_AddItem("Parse error", err.Message)
         LV_AddItem("Error type", err.GetType().Name)
         Exit Sub
      End If

      Dim task = TryCast(sel.Tag, ScheduledTask)
      If task Is Nothing Then Exit Sub

      LV_AddItem("Task Path", task.TaskPath)
      LV_AddItem("URI", task.Uri)
      LV_AddItem("Author", task.Author)
      LV_AddItem("Description", task.Description)
      LV_AddItem("Registration Date", task.RegistrationDate)
      If Not String.IsNullOrEmpty(task.Documentation) Then LV_AddItem("Documentation", task.Documentation)
      LV_AddItem("Enabled", If(task.Enabled, "Yes", "No"))
      LV_AddItem("Hidden", If(task.Hidden, "Yes", "No"))
      LV_AddItem("Run As", task.PrincipalId)
      LV_AddItem("Logon Type", task.LogonType)
      LV_AddItem("Run Level", task.RunLevel)
      LV_AddItem("Multiple Instances", task.MultipleInstancesPolicy)
      LV_AddItem("Priority", task.Priority)
      LV_AddItem("Execution Time Limit", task.ExecutionTimeLimit)
      LV_AddItem("Allow Start On Demand", task.AllowStartOnDemand)
      LV_AddItem("Start When Available", task.StartWhenAvailable)
      LV_AddItem("Disallow If On Batteries", task.DisallowStartIfOnBatteries)

      Dim n As Integer = 0
      For Each a In task.Actions
         n += 1
         LV_AddItem($"Action {n} ({a.Type})", a.Command)
         If Not String.IsNullOrEmpty(a.Arguments) Then LV_AddItem("  Arguments", a.Arguments)
         If Not String.IsNullOrEmpty(a.WorkingDirectory) Then LV_AddItem("  Working Directory", a.WorkingDirectory)
      Next

      n = 0
      For Each t In task.Triggers
         n += 1
         LV_AddItem($"Trigger {n} ({t.Type})", t.Description)
         If Not t.Enabled Then LV_AddItem("  Trigger Enabled", "No")
         If Not String.IsNullOrEmpty(t.EndBoundary) Then LV_AddItem("  End Boundary", t.EndBoundary)
      Next
   End Sub

End Class
