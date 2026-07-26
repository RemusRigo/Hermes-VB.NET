<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmHermes
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()>
   Protected Overrides Sub Dispose(disposing As Boolean)
      Try
         If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
         End If
      Finally
         MyBase.Dispose(disposing)
      End Try
   End Sub

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()>
   Private Sub InitializeComponent()
      lvHermes = New ListView()
      btnCollect = New Button()
      chAction = New ColumnHeader()
      chStatus = New ColumnHeader()
      SuspendLayout()
      ' 
      ' lvHermes
      ' 
      lvHermes.CheckBoxes = True
      lvHermes.Columns.AddRange(New ColumnHeader() {chAction, chStatus})
      lvHermes.FullRowSelect = True
      lvHermes.Location = New Point(1, 1)
      lvHermes.Name = "lvHermes"
      lvHermes.Size = New Size(780, 408)
      lvHermes.TabIndex = 0
      lvHermes.UseCompatibleStateImageBehavior = False
      lvHermes.View = View.Details
      ' 
      ' btnCollect
      ' 
      btnCollect.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnCollect.Location = New Point(720, 414)
      btnCollect.Name = "btnCollect"
      btnCollect.Size = New Size(60, 23)
      btnCollect.TabIndex = 1
      btnCollect.Text = "&Collect"
      btnCollect.UseVisualStyleBackColor = True
      ' 
      ' chAction
      ' 
      chAction.Text = "Action"
      chAction.Width = 400
      ' 
      ' chStatus
      ' 
      chStatus.Text = "Status"
      chStatus.Width = 100
      ' 
      ' frmHermes
      ' 
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      ClientSize = New Size(784, 441)
      Controls.Add(btnCollect)
      Controls.Add(lvHermes)
      Name = "frmHermes"
      Text = "Form1"
      ResumeLayout(False)
   End Sub

   Friend WithEvents lvHermes As ListView
   Friend WithEvents btnCollect As Button
   Friend WithEvents chAction As ColumnHeader
   Friend WithEvents chStatus As ColumnHeader

End Class
