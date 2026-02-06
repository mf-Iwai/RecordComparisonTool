<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDataInfo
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
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.rtxbDataInfo1 = New System.Windows.Forms.RichTextBox()
        Me.rtxbDataInfo2 = New System.Windows.Forms.RichTextBox()
        Me.rdbByte = New System.Windows.Forms.RadioButton()
        Me.rdbDetail = New System.Windows.Forms.RadioButton()
        Me.rdbXml = New System.Windows.Forms.RadioButton()
        Me.lblFullwidthSpace = New System.Windows.Forms.Label()
        Me.lblHalfwidthSpace = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'cmdClose
        '
        Me.cmdClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdClose.Location = New System.Drawing.Point(433, 334)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(139, 36)
        Me.cmdClose.TabIndex = 7
        Me.cmdClose.Text = "閉じる"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'rtxbDataInfo1
        '
        Me.rtxbDataInfo1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rtxbDataInfo1.BackColor = System.Drawing.Color.White
        Me.rtxbDataInfo1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.rtxbDataInfo1.Location = New System.Drawing.Point(12, 12)
        Me.rtxbDataInfo1.Name = "rtxbDataInfo1"
        Me.rtxbDataInfo1.ReadOnly = True
        Me.rtxbDataInfo1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.rtxbDataInfo1.Size = New System.Drawing.Size(560, 155)
        Me.rtxbDataInfo1.TabIndex = 8
        Me.rtxbDataInfo1.Text = ""
        '
        'rtxbDataInfo2
        '
        Me.rtxbDataInfo2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rtxbDataInfo2.BackColor = System.Drawing.Color.White
        Me.rtxbDataInfo2.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.rtxbDataInfo2.Location = New System.Drawing.Point(12, 173)
        Me.rtxbDataInfo2.Name = "rtxbDataInfo2"
        Me.rtxbDataInfo2.ReadOnly = True
        Me.rtxbDataInfo2.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.rtxbDataInfo2.Size = New System.Drawing.Size(560, 155)
        Me.rtxbDataInfo2.TabIndex = 9
        Me.rtxbDataInfo2.Text = ""
        '
        'rdbByte
        '
        Me.rdbByte.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.rdbByte.AutoSize = True
        Me.rdbByte.Location = New System.Drawing.Point(20, 342)
        Me.rdbByte.Name = "rdbByte"
        Me.rdbByte.Size = New System.Drawing.Size(90, 20)
        Me.rdbByte.TabIndex = 10
        Me.rdbByte.TabStop = True
        Me.rdbByte.Text = "Byte比較"
        Me.rdbByte.UseVisualStyleBackColor = True
        '
        'rdbDetail
        '
        Me.rdbDetail.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.rdbDetail.AutoSize = True
        Me.rdbDetail.Location = New System.Drawing.Point(120, 342)
        Me.rdbDetail.Name = "rdbDetail"
        Me.rdbDetail.Size = New System.Drawing.Size(90, 20)
        Me.rdbDetail.TabIndex = 11
        Me.rdbDetail.TabStop = True
        Me.rdbDetail.Text = "詳細比較"
        Me.rdbDetail.UseVisualStyleBackColor = True
        '
        'rdbXml
        '
        Me.rdbXml.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.rdbXml.AutoSize = True
        Me.rdbXml.Location = New System.Drawing.Point(220, 342)
        Me.rdbXml.Name = "rdbXml"
        Me.rdbXml.Size = New System.Drawing.Size(82, 20)
        Me.rdbXml.TabIndex = 12
        Me.rdbXml.TabStop = True
        Me.rdbXml.Text = "XML比較"
        Me.rdbXml.UseVisualStyleBackColor = True
        '
        'lblFullwidthSpace
        '
        Me.lblFullwidthSpace.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblFullwidthSpace.BackColor = System.Drawing.Color.Plum
        Me.lblFullwidthSpace.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblFullwidthSpace.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblFullwidthSpace.Location = New System.Drawing.Point(320, 334)
        Me.lblFullwidthSpace.Margin = New System.Windows.Forms.Padding(3)
        Me.lblFullwidthSpace.Name = "lblFullwidthSpace"
        Me.lblFullwidthSpace.Size = New System.Drawing.Size(50, 36)
        Me.lblFullwidthSpace.TabIndex = 13
        Me.lblFullwidthSpace.Text = "全角" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ｽﾍﾟｰｽ"
        Me.lblFullwidthSpace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblHalfwidthSpace
        '
        Me.lblHalfwidthSpace.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblHalfwidthSpace.BackColor = System.Drawing.Color.LightBlue
        Me.lblHalfwidthSpace.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblHalfwidthSpace.Font = New System.Drawing.Font("ＭＳ ゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblHalfwidthSpace.Location = New System.Drawing.Point(375, 334)
        Me.lblHalfwidthSpace.Margin = New System.Windows.Forms.Padding(3)
        Me.lblHalfwidthSpace.Name = "lblHalfwidthSpace"
        Me.lblHalfwidthSpace.Size = New System.Drawing.Size(52, 36)
        Me.lblHalfwidthSpace.TabIndex = 14
        Me.lblHalfwidthSpace.Text = "半角" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ｽﾍﾟｰｽ"
        Me.lblHalfwidthSpace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmDataInfo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(584, 382)
        Me.Controls.Add(Me.lblHalfwidthSpace)
        Me.Controls.Add(Me.lblFullwidthSpace)
        Me.Controls.Add(Me.rdbXml)
        Me.Controls.Add(Me.rdbDetail)
        Me.Controls.Add(Me.rdbByte)
        Me.Controls.Add(Me.rtxbDataInfo2)
        Me.Controls.Add(Me.rtxbDataInfo1)
        Me.Controls.Add(Me.cmdClose)
        Me.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MinimumSize = New System.Drawing.Size(600, 420)
        Me.Name = "frmDataInfo"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "内容詳細"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents rtxbDataInfo1 As System.Windows.Forms.RichTextBox
    Friend WithEvents rtxbDataInfo2 As System.Windows.Forms.RichTextBox
    Friend WithEvents rdbByte As System.Windows.Forms.RadioButton
    Friend WithEvents rdbDetail As System.Windows.Forms.RadioButton
    Friend WithEvents rdbXml As System.Windows.Forms.RadioButton
    Friend WithEvents lblFullwidthSpace As System.Windows.Forms.Label
    Friend WithEvents lblHalfwidthSpace As System.Windows.Forms.Label
End Class
