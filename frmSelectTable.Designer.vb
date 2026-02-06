<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSelectTable
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        cmdDone = New Button()
        cmdClose = New Button()
        cmbSchema = New ComboBox()
        lstTable = New ListBox()
        cmdAllAdd = New Button()
        cmdSingleAdd = New Button()
        cmdSingleDelete = New Button()
        cmdAllDelete = New Button()
        lstTargetTable = New ListBox()
        Label1 = New Label()
        Label2 = New Label()
        SuspendLayout()
        ' 
        ' cmdDone
        ' 
        cmdDone.Location = New Point(293, 418)
        cmdDone.Name = "cmdDone"
        cmdDone.Size = New Size(99, 39)
        cmdDone.TabIndex = 0
        cmdDone.Text = "確定"
        cmdDone.UseVisualStyleBackColor = True
        ' 
        ' cmdClose
        ' 
        cmdClose.Location = New Point(411, 418)
        cmdClose.Name = "cmdClose"
        cmdClose.Size = New Size(99, 39)
        cmdClose.TabIndex = 1
        cmdClose.Text = "終了"
        cmdClose.UseVisualStyleBackColor = True
        ' 
        ' cmbSchema
        ' 
        cmbSchema.FormattingEnabled = True
        cmbSchema.Location = New Point(12, 35)
        cmbSchema.Name = "cmbSchema"
        cmbSchema.Size = New Size(176, 23)
        cmbSchema.TabIndex = 2
        ' 
        ' lstTable
        ' 
        lstTable.FormattingEnabled = True
        lstTable.ItemHeight = 15
        lstTable.Location = New Point(12, 113)
        lstTable.Name = "lstTable"
        lstTable.Size = New Size(204, 289)
        lstTable.TabIndex = 3
        ' 
        ' cmdAllAdd
        ' 
        cmdAllAdd.Location = New Point(237, 153)
        cmdAllAdd.Name = "cmdAllAdd"
        cmdAllAdd.Size = New Size(49, 40)
        cmdAllAdd.TabIndex = 4
        cmdAllAdd.Text = ">>"
        cmdAllAdd.UseVisualStyleBackColor = True
        ' 
        ' cmdSingleAdd
        ' 
        cmdSingleAdd.Location = New Point(237, 210)
        cmdSingleAdd.Name = "cmdSingleAdd"
        cmdSingleAdd.Size = New Size(49, 40)
        cmdSingleAdd.TabIndex = 5
        cmdSingleAdd.Text = ">"
        cmdSingleAdd.UseVisualStyleBackColor = True
        ' 
        ' cmdSingleDelete
        ' 
        cmdSingleDelete.Location = New Point(237, 268)
        cmdSingleDelete.Name = "cmdSingleDelete"
        cmdSingleDelete.Size = New Size(49, 40)
        cmdSingleDelete.TabIndex = 6
        cmdSingleDelete.Text = "<"
        cmdSingleDelete.UseVisualStyleBackColor = True
        ' 
        ' cmdAllDelete
        ' 
        cmdAllDelete.Location = New Point(237, 325)
        cmdAllDelete.Name = "cmdAllDelete"
        cmdAllDelete.Size = New Size(49, 40)
        cmdAllDelete.TabIndex = 7
        cmdAllDelete.Text = "<<"
        cmdAllDelete.UseVisualStyleBackColor = True
        ' 
        ' lstTargetTable
        ' 
        lstTargetTable.FormattingEnabled = True
        lstTargetTable.ItemHeight = 15
        lstTargetTable.Location = New Point(306, 113)
        lstTargetTable.Name = "lstTargetTable"
        lstTargetTable.Size = New Size(204, 289)
        lstTargetTable.TabIndex = 8
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 13)
        Label1.Name = "Label1"
        Label1.Size = New Size(66, 15)
        Label1.TabIndex = 9
        Label1.Text = "スキーマ選択"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 86)
        Label2.Name = "Label2"
        Label2.Size = New Size(66, 15)
        Label2.TabIndex = 10
        Label2.Text = "テーブル選択"
        ' 
        ' frmSelectTable
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(538, 469)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(lstTargetTable)
        Controls.Add(cmdAllDelete)
        Controls.Add(cmdSingleDelete)
        Controls.Add(cmdSingleAdd)
        Controls.Add(cmdAllAdd)
        Controls.Add(lstTable)
        Controls.Add(cmbSchema)
        Controls.Add(cmdClose)
        Controls.Add(cmdDone)
        Name = "frmSelectTable"
        Text = "テーブル選択"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmdDone As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmbSchema As ComboBox
    Friend WithEvents lstTable As ListBox
    Friend WithEvents cmdAllAdd As Button
    Friend WithEvents cmdSingleAdd As Button
    Friend WithEvents cmdSingleDelete As Button
    Friend WithEvents cmdAllDelete As Button
    Friend WithEvents lstTargetTable As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
End Class
