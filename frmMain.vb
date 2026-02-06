Public Class frmMain


#Region "グローバル変数"
    Private CllControl As classlControl
    Private FrmComp1Panel As frmConnectionPanel
    Private FrmComp2Panel As frmConnectionPanel
#End Region

#Region "プロパティ"
    Private Property PCLlControl As classlControl
        Get
            Return CllControl
        End Get
        Set(value As classlControl)
            CllControl = value
        End Set
    End Property
#End Region

#Region "コンストラクタ"
    Public Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()
        ' InitializeComponent() 呼び出しの後で初期化を追加します。

        'DB接続設定パネル配置
        FrmComp1Panel = New frmConnectionPanel
        FrmComp2Panel = New frmConnectionPanel

        ''IRISパネルを追加
        grpComp1.Controls.Add(FrmComp1Panel.pnlIRIS)
        grpComp1.Controls("pnlIRIS").Dock = DockStyle.Fill
        grpComp2.Controls.Add(FrmComp2Panel.pnlIRIS)
        grpComp2.Controls("pnlIRIS").Dock = DockStyle.Fill

    End Sub

    Protected Overrides Sub Finalize()
        CllControl = Nothing
        FrmComp1Panel.Dispose()
        FrmComp2Panel.Dispose()

        MyBase.Finalize()
    End Sub

#End Region


#Region "イベント"
    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click
        '画面終了
        Me.Close()
    End Sub

    Private Sub cmdComparison_Click(sender As Object, e As EventArgs) Handles cmdComparison.Click

        Dim dlgResult As DialogResult
        Dim frmComparison As frmComparison

        '//--------------------------------------------------------------------
        '//
        '// コントロールクラス生成
        '//
        '//--------------------------------------------------------------------

        If CllControl Is Nothing Then
            CllControl = New classlControl
        End If

        'コントロールクラスへパネルを追加
        CllControl.PFRmConnectionPanel_Before = FrmComp1Panel
        CllControl.PFRmConnectionPanel_After = FrmComp2Panel

        '比較対象スキーマセット
        CllControl.PSTrSchemaName = CllControl.PFRmConnectionPanel_Before.PSTrTargetSchema



        '//--------------------------------------------------------------------
        '//
        '// 比較画面起動
        '//
        '//--------------------------------------------------------------------
        frmComparison = New frmComparison(PCLlControl)

        Try
            dlgResult = frmComparison.ShowDialog(Me)
        Catch ex As Exception
            '例外メッセージ表示処理
            Call MSUbDisplayExceptionMessage(ex)
        Finally
            'クリア
            frmComparison = Nothing
            CllControl = Nothing
        End Try
    End Sub

    Private Sub cmdSelectTable_Click(sender As Object, e As EventArgs) Handles cmdSelectTable.Click
        '//--------------------------------------------------------------------
        '//
        '// コントロールクラス生成
        '//
        '//--------------------------------------------------------------------

        If CllControl Is Nothing Then
            CllControl = New classlControl
        End If

        'コントロールクラスへパネルを追加
        CllControl.PFRmConnectionPanel_Before = FrmComp1Panel
        CllControl.PFRmConnectionPanel_After = FrmComp2Panel

        '//--------------------------------------------------------------------
        '//
        '// テーブル選択画面起動
        '//
        '//--------------------------------------------------------------------
        Dim dlgResult As DialogResult
        Dim frmSelectTable As frmSelectTable
        frmSelectTable = New frmSelectTable(CllControl)

        Try
            dlgResult = frmSelectTable.ShowDialog(Me)
        Catch ex As Exception
            '例外メッセージ表示処理
            Call MSUbDisplayExceptionMessage(ex)
        Finally
            'クリア
            frmSelectTable = Nothing
        End Try
    End Sub
#End Region

End Class
