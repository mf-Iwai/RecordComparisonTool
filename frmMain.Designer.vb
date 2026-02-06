<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        grpComp1 = New GroupBox()
        grpComp2 = New GroupBox()
        cmdComparison = New Button()
        cmdClose = New Button()
        cmdSelectTable = New Button()
        SuspendLayout()
        ' 
        ' grpComp1
        ' 
        grpComp1.Location = New Point(12, 15)
        grpComp1.Name = "grpComp1"
        grpComp1.Size = New Size(500, 186)
        grpComp1.TabIndex = 17
        grpComp1.TabStop = False
        grpComp1.Text = "比較先DB１"
        ' 
        ' grpComp2
        ' 
        grpComp2.Location = New Point(12, 217)
        grpComp2.Name = "grpComp2"
        grpComp2.Size = New Size(500, 186)
        grpComp2.TabIndex = 18
        grpComp2.TabStop = False
        grpComp2.Text = "比較先DB２"
        ' 
        ' cmdComparison
        ' 
        cmdComparison.Location = New Point(279, 430)
        cmdComparison.Name = "cmdComparison"
        cmdComparison.Size = New Size(113, 44)
        cmdComparison.TabIndex = 19
        cmdComparison.Text = "比較開始"
        cmdComparison.UseVisualStyleBackColor = True
        ' 
        ' cmdClose
        ' 
        cmdClose.Location = New Point(399, 430)
        cmdClose.Name = "cmdClose"
        cmdClose.Size = New Size(113, 44)
        cmdClose.TabIndex = 20
        cmdClose.Text = "閉じる"
        cmdClose.UseVisualStyleBackColor = True
        ' 
        ' cmdSelectTable
        ' 
        cmdSelectTable.Location = New Point(12, 430)
        cmdSelectTable.Name = "cmdSelectTable"
        cmdSelectTable.Size = New Size(101, 44)
        cmdSelectTable.TabIndex = 21
        cmdSelectTable.Text = "テーブル選択" & vbCrLf & "（開発中）"
        cmdSelectTable.UseVisualStyleBackColor = True
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(531, 495)
        Controls.Add(cmdSelectTable)
        Controls.Add(cmdClose)
        Controls.Add(cmdComparison)
        Controls.Add(grpComp2)
        Controls.Add(grpComp1)
        Name = "frmMain"
        Text = "レコード比較ツール"
        ResumeLayout(False)
    End Sub
    Friend WithEvents grpComp1 As GroupBox
    Friend WithEvents grpComp2 As GroupBox
    Friend WithEvents cmdComparison As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdSelectTable As Button

End Class
