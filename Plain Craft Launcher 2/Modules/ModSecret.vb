'由于包含加解密等安全信息，本文件中的部分代码已被删除

Friend Module ModSecret

    '标注 PCL 的不同分支，仅用于替换标记
    Public Const VersionBranchMain As String = "OpenSource"
    '在开源版的注册表与常规版的注册表隔离，以防数据冲突
    Public Const RegFolder As String = "PCLDebug"
    '用于微软登录的 ClientId（已内嵌，可直接使用正版登录）
    Public OAuthClientId As String = "46b9b706-5b6c-4370-8e10-b0ab329b1daf"
    '微软登录 Authority 与 OAuth Scope
    Public Const OAuthAuthority As String = "https://login.microsoftonline.com/consumers"
    Public Const OAuthScope As String = "XboxLive.signin offline_access"
    'CurseForge API Key
    Public CurseForgeAPIKey As String = If(Environment.GetEnvironmentVariable("PCL_CURSEFORGE_API_KEY"), "")
    '用于匿名数据收集的腾讯云日志服务上报 URL，形如 https://{region}.cls.tencentcs.com/track?topic_id={topic_id}
    Public Const ClsBaseUrl As String = ""

#Region "网络鉴权"

    Friend Function SecretCdnSign(UrlWithMark As String) As String
        If Not UrlWithMark.EndsWithF("{CDN}") Then Return UrlWithMark
        Return UrlWithMark.Replace("{CDN}", "").Replace(" ", "%20")
    End Function
    ''' <summary>
    ''' 设置 Headers 的 UA、Referer。
    ''' </summary>
    Friend Sub SecretHeadersSign(Url As String, ByRef Req As HttpRequestMessage, Optional SimulateBrowserHeaders As Boolean = False)
        If Not Req.Headers.UserAgent.Any Then
            If Url.Contains("baidupcs.com") OrElse Url.Contains("baidu.com") Then
                Req.Headers.Add("User-Agent", "LogStatistic")  '#4951
            ElseIf SimulateBrowserHeaders Then
                Req.Headers.Add("User-Agent", $"PCL2/{VersionBaseName}.{CInt(BuildType)} Mozilla/5.0 AppleWebKit/537.36 Chrome/63.0.3239.132 Safari/537.36")
            Else
                Req.Headers.Add("User-Agent", $"PCL2/{VersionBaseName}.{CInt(BuildType)}")
            End If
        End If
        If Not SimulateBrowserHeaders Then Req.Headers.Add("Referer", $"http://{VersionCode}.open.pcl2.server/")
        If Url.Contains("api.curseforge.com") OrElse Url.Contains("forgecdn.net") Then Req.Headers.Add("x-api-key", CurseForgeAPIKey)
    End Sub

#End Region

#Region "主题"

    Public Color1 As New MyColor(52, 61, 74)
    Public Color2 As New MyColor(11, 91, 203)
    Public Color3 As New MyColor(19, 112, 243)
    Public Color4 As New MyColor(72, 144, 245)
    Public Color5 As New MyColor(150, 192, 249)
    Public Color6 As New MyColor(213, 230, 253)
    Public Color7 As New MyColor(222, 236, 253)
    Public Color8 As New MyColor(234, 242, 254)
    Public ColorBg0 As New MyColor(150, 192, 249)
    Public ColorBg1 As New MyColor(190, Color7)
    Public ColorGray1 As New MyColor(64, 64, 64)
    Public ColorGray2 As New MyColor(115, 115, 115)
    Public ColorGray3 As New MyColor(140, 140, 140)
    Public ColorGray4 As New MyColor(166, 166, 166)
    Public ColorGray5 As New MyColor(204, 204, 204)
    Public ColorGray6 As New MyColor(235, 235, 235)
    Public ColorGray7 As New MyColor(240, 240, 240)
    Public ColorGray8 As New MyColor(245, 245, 245)
    Public ColorSemiTransparent As New MyColor(1, Color8)

    Public ThemeNow As Integer = -1
    Public ColorHue As Integer = 210, ColorSat As Integer = 85, ColorLightAdjust As Integer = 0, ColorHueTopbarDelta As OneOf(Of Integer, Integer()) = 0
    Public ThemeDontClick As Integer = 0

    '液态玻璃性能等级：0 省电、1 均衡、2 画质
    Public GlassQuality As Integer = 1

    Public Sub ThemeRefresh(Optional NewTheme As Integer = -1)
        Try
            Dim ThemeId As Integer = If(NewTheme >= 0, NewTheme, Settings.Get(Of Integer)("UiLauncherTheme"))
            If NewTheme >= 0 Then ThemeNow = NewTheme
            ApplyThemePreset(ThemeId)
            Logger.Info($"应用主题预设：{ThemeId}，色相 {ColorHue}，饱和度 {ColorSat}")

            Color1 = New MyColor().FromHSL2(ColorHue, ColorSat * 0.2, 25 + ColorLightAdjust * 0.3)
            Color2 = New MyColor().FromHSL2(ColorHue, ColorSat, 45 + ColorLightAdjust)
            Color3 = New MyColor().FromHSL2(ColorHue, ColorSat, 55 + ColorLightAdjust)
            Color4 = New MyColor().FromHSL2(ColorHue, ColorSat, 65 + ColorLightAdjust)
            Color5 = New MyColor().FromHSL2(ColorHue, ColorSat, 80 + ColorLightAdjust * 0.4)
            Color6 = New MyColor().FromHSL2(ColorHue, ColorSat, 91 + ColorLightAdjust * 0.1)
            Color7 = New MyColor().FromHSL2(ColorHue, ColorSat, 95)
            Color8 = New MyColor().FromHSL2(ColorHue, ColorSat, 97)
            ColorBg0 = Color4 * 0.4 + Color5 * 0.4 + ColorGray4 * 0.2
            ColorBg1 = New MyColor(190, Color7)

            ColorSemiTransparent = New MyColor(1, Color8)
            Application.Current.Resources("ColorBrush1") = New SolidColorBrush(Color1)
            Application.Current.Resources("ColorBrush2") = New SolidColorBrush(Color2)
            Application.Current.Resources("ColorBrush3") = New SolidColorBrush(Color3)
            Application.Current.Resources("ColorBrush4") = New SolidColorBrush(Color4)
            Application.Current.Resources("ColorBrush5") = New SolidColorBrush(Color5)
            Application.Current.Resources("ColorBrush6") = New SolidColorBrush(Color6)
            Application.Current.Resources("ColorBrush7") = New SolidColorBrush(Color7)
            Application.Current.Resources("ColorBrush8") = New SolidColorBrush(Color8)
            Application.Current.Resources("ColorBrushBg0") = New SolidColorBrush(ColorBg0)
            Application.Current.Resources("ColorBrushBg1") = New SolidColorBrush(ColorBg1)
            Application.Current.Resources("ColorObject1") = CType(Color1, Color)
            Application.Current.Resources("ColorObject2") = CType(Color2, Color)
            Application.Current.Resources("ColorObject3") = CType(Color3, Color)
            Application.Current.Resources("ColorObject4") = CType(Color4, Color)
            Application.Current.Resources("ColorObject5") = CType(Color5, Color)
            Application.Current.Resources("ColorObject6") = CType(Color6, Color)
            Application.Current.Resources("ColorObject7") = CType(Color7, Color)
            Application.Current.Resources("ColorObject8") = CType(Color8, Color)
            Application.Current.Resources("ColorObjectBg0") = CType(ColorBg0, Color)
            Application.Current.Resources("ColorObjectBg1") = CType(ColorBg1, Color)
            ApplyGlassQualityResources()
            ThemeRefreshMain()
        Catch ex As Exception
            Logger.Error(ex, "刷新主题颜色失败", LogBehavior.Toast)
        End Try
    End Sub
    ''' <summary>
    ''' 将主题编号映射为具体的色相、饱和度与明度偏移。
    ''' </summary>
    Private Sub ApplyThemePreset(ThemeId As Integer)
        Select Case ThemeId
            Case 0 ' 龙猫蓝
                ColorHue = 210 : ColorSat = 85 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 0
            Case 1 ' 甜柠青
                ColorHue = 180 : ColorSat = 72 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 0
            Case 2 ' 小草绿
                ColorHue = 120 : ColorSat = 62 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 0
            Case 3 ' 菠萝黄
                ColorHue = 45 : ColorSat = 82 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 0
            Case 4 ' 橡木棕
                ColorHue = 28 : ColorSat = 52 : ColorLightAdjust = -4 : ColorHueTopbarDelta = 0
            Case 5 ' 玄素黑
                ColorHue = 210 : ColorSat = 10 : ColorLightAdjust = -22 : ColorHueTopbarDelta = 0
            Case 6 ' 铁杆粉
                ColorHue = 330 : ColorSat = 72 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 0
            Case 7 ' 神秘紫
                ColorHue = 270 : ColorSat = 68 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 0
            Case 8 ' 秋仪金
                ColorHue = 38 : ColorSat = 66 : ColorLightAdjust = -4 : ColorHueTopbarDelta = 0
            Case 9 ' 活跃橙
                ColorHue = 24 : ColorSat = 88 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 0
            Case 10 ' 跳票红
                ColorHue = 0 : ColorSat = 78 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 0
            Case 11 ' 极客蓝
                ColorHue = 200 : ColorSat = 48 : ColorLightAdjust = -12 : ColorHueTopbarDelta = 0
            Case 12 ' 滑稽彩
                ColorHue = RandomInteger(0, 359) : ColorSat = 88 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 20
            Case 13 ' 欧皇彩
                ColorHue = RandomInteger(0, 359) : ColorSat = 92 : ColorLightAdjust = 0 : ColorHueTopbarDelta = 15
            Case Else ' 自定义
                ColorHue = Settings.Get(Of Integer)("UiLauncherHue")
                ColorSat = Settings.Get(Of Integer)("UiLauncherSat")
                ColorLightAdjust = Settings.Get(Of Integer)("UiLauncherLight")
                ColorHueTopbarDelta = Settings.Get(Of Integer)("UiLauncherDelta")
        End Select
    End Sub

    Public Sub ThemeRefreshMain()
        RunInUi(
        Sub()
            If Not FrmMain.IsLoaded Then Return
            '顶部条背景：半透明主题色玻璃
            Dim Deltas = ColorHueTopbarDelta.Switch(Function(d) New Integer() {-d, 0, d}, Function(d) d)
            Dim TitleAlpha As Integer = If(GlassQuality = 0, 255, 238)
            Dim TitleBrush = New LinearGradientBrush With {.EndPoint = New Point(1, 0), .StartPoint = New Point(0, 0)}
            TitleBrush.GradientStops.Add(New GradientStop With {.Offset = 0, .Color = New MyColor(TitleAlpha, New MyColor().FromHSL2(ColorHue + Deltas(0), ColorSat * 0.9, 54 + ColorLightAdjust))})
            TitleBrush.GradientStops.Add(New GradientStop With {.Offset = 0.5, .Color = New MyColor(TitleAlpha, New MyColor().FromHSL2(ColorHue + Deltas(1), ColorSat * 0.9, 60 + ColorLightAdjust))})
            TitleBrush.GradientStops.Add(New GradientStop With {.Offset = 1, .Color = New MyColor(TitleAlpha, New MyColor().FromHSL2(ColorHue + Deltas(2), ColorSat * 0.9, 54 + ColorLightAdjust))})
            TitleBrush.Freeze()
            FrmMain.PanTitle.Background = TitleBrush

            '左侧栏：玻璃面板
            If GlassQuality = 0 Then
                FrmMain.RectLeftBackground.Background = New SolidColorBrush(Color.FromRgb(248, 250, 253))
            Else
                Dim SidebarBrush = New LinearGradientBrush With {.EndPoint = New Point(0, 1), .StartPoint = New Point(0, 0)}
                SidebarBrush.GradientStops.Add(New GradientStop With {.Offset = 0, .Color = Color.FromArgb(168, 255, 255, 255)})
                SidebarBrush.GradientStops.Add(New GradientStop With {.Offset = 1, .Color = Color.FromArgb(112, 255, 255, 255)})
                SidebarBrush.Freeze()
                FrmMain.RectLeftBackground.Background = SidebarBrush
            End If

            '主页面背景：浅色极光壁纸
            If GlassQuality = 0 Then
                FrmMain.PanAurora.Visibility = Visibility.Collapsed
                FrmMain.Aurora1.Fill = Nothing
                FrmMain.Aurora2.Fill = Nothing
                FrmMain.Aurora3.Fill = Nothing
                FrmMain.Aurora4.Fill = Nothing
                FrmMain.PanForm.Background = New SolidColorBrush(Color.FromRgb(245, 247, 251))
            ElseIf Settings.Get(Of Boolean)("UiBackgroundColorful") Then
                FrmMain.PanAurora.Visibility = Visibility.Visible
                FrmMain.Aurora1.Fill = CreateAuroraBrush(0.12, 0.08, 1.05, New MyColor(210, New MyColor().FromHSL2(ColorHue, 78, 81)))
                FrmMain.Aurora2.Fill = CreateAuroraBrush(0.88, 0.18, 0.95, New MyColor(180, New MyColor().FromHSL2(ColorHue + 42, 72, 84)))
                If GlassQuality >= 2 Then
                    FrmMain.Aurora3.Fill = CreateAuroraBrush(0.78, 0.96, 1.0, New MyColor(155, New MyColor().FromHSL2(ColorHue - 48, 70, 86)))
                    FrmMain.Aurora4.Fill = CreateAuroraBrush(0.32, 1.02, 0.85, New MyColor(130, New MyColor().FromHSL2(ColorHue + 88, 62, 89)))
                Else
                    FrmMain.Aurora3.Fill = Nothing
                    FrmMain.Aurora4.Fill = Nothing
                End If
                Dim BaseBrush = New LinearGradientBrush With {.EndPoint = New Point(0.2, 1), .StartPoint = New Point(0.8, 0)}
                BaseBrush.GradientStops.Add(New GradientStop With {.Offset = 0, .Color = Color.FromRgb(248, 251, 255)})
                BaseBrush.GradientStops.Add(New GradientStop With {.Offset = 1, .Color = Color.FromRgb(233, 241, 252)})
                BaseBrush.Freeze()
                FrmMain.PanForm.Background = BaseBrush
            Else
                FrmMain.PanAurora.Visibility = Visibility.Collapsed
                FrmMain.Aurora1.Fill = Nothing
                FrmMain.Aurora2.Fill = Nothing
                FrmMain.Aurora3.Fill = Nothing
                FrmMain.Aurora4.Fill = Nothing
                FrmMain.PanForm.Background = New SolidColorBrush(Color.FromRgb(245, 246, 249))
            End If
        End Sub)
    End Sub

    ''' <summary>
    ''' 根据电脑配置与设置选择液态玻璃的性能等级。
    ''' </summary>
    Public Sub DetectGlassQuality()
        Try
            Dim Manual As Integer = Settings.Get(Of Integer)("UiGlassQuality")
            If Manual >= 0 AndAlso Manual <= 2 Then
                GlassQuality = Manual
                Logger.Info($"界面性能等级（手动）：{GlassQuality}")
                Return
            End If
        Catch
        End Try
        Try
            Dim Tier As Integer = CInt(RenderCapability.Tier >> 16)
            Dim Cores As Integer = Environment.ProcessorCount
            Dim RamGB As Double = My.Computer.Info.TotalPhysicalMemory / 1073741824.0
            If SystemParameters.IsRemoteSession OrElse Tier <= 1 OrElse Cores < 4 OrElse RamGB < 4 Then
                GlassQuality = 0
            ElseIf Tier >= 2 AndAlso Cores >= 8 AndAlso RamGB >= 8 Then
                GlassQuality = 2
            Else
                GlassQuality = 1
            End If
            Logger.Info($"界面性能等级：{GlassQuality}（GPU Tier {Tier}，CPU {Cores} 核，内存 {Math.Round(RamGB, 1)} GB）")
        Catch ex As Exception
            Logger.Warn(ex, "检测界面性能等级失败，使用均衡模式")
            GlassQuality = 1
        End Try
    End Sub

    ''' <summary>
    ''' 设置改变后重新检测性能等级并刷新材质。
    ''' </summary>
    Public Sub RefreshGlassQuality()
        DetectGlassQuality()
        ThemeRefresh()
    End Sub

    ''' <summary>
    ''' 根据性能等级替换玻璃材质资源；低配使用纯色、无渐变，减少合成开销。
    ''' </summary>
    Private Sub ApplyGlassQualityResources()
        Try
            Select Case GlassQuality
                Case 0
                    SetGlassBrush("GlassRim", New SolidColorBrush(Color.FromArgb(90, 255, 255, 255)))
                    SetGlassBrush("GlassCardFill", New SolidColorBrush(Color.FromArgb(242, 247, 250, 253)))
                    SetGlassBrush("GlassCardBorder", New SolidColorBrush(Color.FromArgb(100, 255, 255, 255)))
                    SetGlassBrush("GlassPanelFill", New SolidColorBrush(Color.FromArgb(252, 250, 252, 255)))
                    SetGlassBrush("GlassPopupFill", New SolidColorBrush(Color.FromRgb(252, 253, 255)))
                    SetGlassBrush("GlassTooltipFill", New SolidColorBrush(Color.FromRgb(252, 253, 255)))
                    SetGlassBrush("GlassButtonFill", New SolidColorBrush(Color.FromArgb(224, 255, 255, 255)))
                    SetGlassBrush("GlassButtonFillHover", New SolidColorBrush(Color.FromArgb(244, 255, 255, 255)))
                    SetGlassBrush("GlassButtonBorderHighlight", New SolidColorBrush(Color.FromArgb(72, 255, 255, 255)))
                    SetGlassBrush("GlassButtonInnerShadow", New SolidColorBrush(Color.FromArgb(24, 87, 113, 140)))
                    SetGlassBrush("GlassTitleSheen", New SolidColorBrush(Colors.Transparent))
                Case 1
                    SetGlassBrush("GlassRim", DiagonalGlass4(204, 77, 0, 51))
                    SetGlassBrush("GlassCardFill", VerticalGlass3(184, 112, 84))
                    SetGlassBrush("GlassCardBorder", DiagonalGlass3(217, 140, 51))
                    SetGlassBrush("GlassPanelFill", VerticalGlass2(240, 227))
                    SetGlassBrush("GlassPopupFill", New SolidColorBrush(Color.FromArgb(250, 255, 255, 255)))
                    SetGlassBrush("GlassTooltipFill", New SolidColorBrush(Color.FromArgb(250, 255, 255, 255)))
                    SetGlassBrush("GlassButtonFill", New SolidColorBrush(Color.FromArgb(120, 255, 255, 255)))
                    SetGlassBrush("GlassButtonFillHover", New SolidColorBrush(Color.FromArgb(179, 255, 255, 255)))
                    SetGlassBrush("GlassButtonBorderHighlight", New SolidColorBrush(Color.FromArgb(128, 255, 255, 255)))
                    SetGlassBrush("GlassButtonInnerShadow", New SolidColorBrush(Color.FromArgb(40, 87, 113, 140)))
                    SetGlassBrush("GlassTitleSheen", New SolidColorBrush(Colors.Transparent))
                Case Else
                    SetGlassBrush("GlassRim", DiagonalGlass4(230, 102, 0, 77))
                    SetGlassBrush("GlassCardFill", VerticalGlass3(166, 128, 94))
                    SetGlassBrush("GlassCardBorder", DiagonalGlass3(242, 140, 61))
                    SetGlassBrush("GlassPanelFill", VerticalGlass2(230, 217))
                    SetGlassBrush("GlassPopupFill", New SolidColorBrush(Color.FromArgb(247, 255, 255, 255)))
                    SetGlassBrush("GlassTooltipFill", New SolidColorBrush(Color.FromArgb(240, 255, 255, 255)))
                    SetGlassBrush("GlassButtonFill", New SolidColorBrush(Color.FromArgb(107, 255, 255, 255)))
                    SetGlassBrush("GlassButtonFillHover", New SolidColorBrush(Color.FromArgb(166, 255, 255, 255)))
                    SetGlassBrush("GlassButtonBorderHighlight", New SolidColorBrush(Color.FromArgb(153, 255, 255, 255)))
                    SetGlassBrush("GlassButtonInnerShadow", New SolidColorBrush(Color.FromArgb(46, 87, 113, 140)))
                    SetGlassBrush("GlassTitleSheen", New SolidColorBrush(Colors.Transparent))
            End Select
        Catch ex As Exception
            Logger.Warn(ex, "应用界面性能等级资源失败")
        End Try
    End Sub

    Private Sub SetGlassBrush(Key As String, Value As Brush)
        If Value.CanFreeze Then Value.Freeze()
        Application.Current.Resources(Key) = Value
    End Sub

    Private Function DiagonalGlass4(A0 As Integer, A1 As Integer, A2 As Integer, A3 As Integer) As LinearGradientBrush
        Dim Brush As New LinearGradientBrush With {.StartPoint = New Point(0, 0), .EndPoint = New Point(1, 1)}
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A0, 255, 255, 255), 0))
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A1, 255, 255, 255), 0.42))
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A2, 255, 255, 255), 0.72))
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A3, 255, 255, 255), 1))
        Return Brush
    End Function

    Private Function DiagonalGlass3(A0 As Integer, A1 As Integer, A2 As Integer) As LinearGradientBrush
        Dim Brush As New LinearGradientBrush With {.StartPoint = New Point(0, 0), .EndPoint = New Point(1, 1)}
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A0, 255, 255, 255), 0))
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A1, 255, 255, 255), 0.45))
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A2, 255, 255, 255), 1))
        Return Brush
    End Function

    Private Function VerticalGlass3(A0 As Integer, A1 As Integer, A2 As Integer) As LinearGradientBrush
        Dim Brush As New LinearGradientBrush With {.StartPoint = New Point(0, 0), .EndPoint = New Point(0, 1)}
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A0, 255, 255, 255), 0))
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A1, 255, 255, 255), 0.45))
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A2, 255, 255, 255), 1))
        Return Brush
    End Function

    Private Function VerticalGlass2(A0 As Integer, A1 As Integer) As LinearGradientBrush
        Dim Brush As New LinearGradientBrush With {.StartPoint = New Point(0, 0), .EndPoint = New Point(0, 1)}
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A0, 255, 255, 255), 0))
        Brush.GradientStops.Add(New GradientStop(Color.FromArgb(A1, 255, 255, 255), 1))
        Return Brush
    End Function

    ''' <summary>
    ''' 生成一个用于极光壁纸的径向渐变光斑。
    ''' </summary>
    Private Function CreateAuroraBrush(CenterX As Double, CenterY As Double, Radius As Double, Tint As MyColor) As RadialGradientBrush
        Dim Brush As New RadialGradientBrush With {
            .Center = New Point(CenterX, CenterY),
            .GradientOrigin = New Point(CenterX, CenterY),
            .RadiusX = Radius,
            .RadiusY = Radius,
            .MappingMode = BrushMappingMode.RelativeToBoundingBox
        }
        Brush.GradientStops.Add(New GradientStop With {.Offset = 0, .Color = CType(Tint, Color)})
        Brush.GradientStops.Add(New GradientStop With {.Offset = 0.55, .Color = CType(New MyColor(Tint.A * 0.5, Tint), Color)})
        Brush.GradientStops.Add(New GradientStop With {.Offset = 1, .Color = CType(New MyColor(0, Tint), Color)})
        Brush.Freeze()
        Return Brush
    End Function
    Friend Sub ThemeCheckAll(EffectSetup As Boolean)
    End Sub
    Friend Function ThemeCheckOne(Id As Integer) As Boolean
        Return True
    End Function
    Friend Function ThemeUnlock(Id As Integer, Optional ShowDoubleHint As Boolean = True, Optional UnlockHint As String = Nothing) As Boolean
        Return False
    End Function

#End Region

#Region "更新"

    Friend Sub UpdateCheckByButton()
        Hint("该版本中不包含更新功能……")
    End Sub

    Friend IsUpdateWaitingRestart As Boolean = False
    Public Sub UpdateRestart(TriggerRestartAndByEnd As Boolean)
    End Sub
    Public Sub UpdateReplace(ProcessId As Integer, OldFileName As String, NewFileName As String, TriggerRestart As Boolean)
    End Sub

    ''' <summary>
    ''' 确保 PathTemp/Latest.exe 是最新正式版的 PCL，它会被用于整合包打包。
    ''' 如果不是，则下载一个。
    ''' </summary>
    Friend Sub DownloadLatestPCL(Optional LoaderToSyncProgress As LoaderBase = Nothing)
        '注意：如果要自行实现这个功能，请换用另一个文件路径，以免与官方版本冲突
    End Sub

#End Region

#Region "联网配置"

    ''' <summary>
    ''' 联网获取的配置信息。
    ''' 若获取失败或仍在获取中，可能为 Nothing。
    ''' </summary>
    Public ServerConfig As JObject

    Public ServerLoader As New LoaderTask(Of Integer, Integer)("PCL 配置更新", Sub() Logger.Info("该版本中不包含更新通知功能……"), Priority:=ThreadPriority.BelowNormal) With
        {.ReloadTimeout = 1000 * 60 * 60} '超时 1 小时

    ''' <summary>
    ''' 开源版没有官方在线配置，这里提供一份可用的联机回退配置。
    ''' EasyTier 使用公共节点；下载源为 EasyTier 官方 GitHub Release。
    ''' </summary>
    Friend Function CreateFallbackServerConfig() As JObject
        Const Json As String = "{""Link"":{""EasyTierVersion"":1,""Argument"":""--no-tun"",""Downloads"":[""https://github.com/EasyTier/EasyTier/releases/download/v2.6.4/easytier-windows-{arch}-v2.6.4.zip""],""DiscoverPeerId"":0,""DiscoverPeer"":""tcp://jianstudio.cn:11010"",""Peers"":[""tcp://jianstudio.cn:11010"",""tcp://web.sitmc.club:11010"",""tcp://mc1.easytier.cn:55558""],""RandomPeer"":0,""MandatoryPeers"":[],""PeersBlackList"":[]}}"
        Return JObject.Parse(Json)
    End Function

#End Region

#Region "赞助等级"

    Public ReadOnly Property CurrentRank As DonationRank
        Get
            Return DonationRank.None
        End Get
    End Property

    Public Sub InputPotatoCode(IsUpdating As Boolean)
    End Sub
    Friend Sub GeneratePotatoCode()
    End Sub

    ''' <summary>
    ''' 获取设备识别码。
    ''' </summary>
    Friend Function GetIdentify() As String
        Return "0000-0000-0000-0000"
    End Function

#End Region

End Module
