using System.IO;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Samples;
using MarsRomantik.Game.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MarsRomantik.EditorTools
{
    /// <summary>
    /// Görsel QA için ekran görüntüleri üretir (menü: MarsRomantik → QA ekran görüntüleri). Vitrin haritasını
    /// boş bir sahnede, oyundaki kamera açısıyla ve oyundaki düşük çözünürlükle çizer; en yakın, varsayılan
    /// ve en uzak yakınlaştırmada 3 kat büyütülmüş PNG'ler kaydeder. Komut satırından:
    /// <c>Unity -batchmode -projectPath ... -executeMethod MarsRomantik.EditorTools.QaCapture.Run -quit</c>
    /// </summary>
    public static class QaCapture
    {
        public const string OutputFolder = "QA-Captures";
        private const int Upscale = 1; // Bauhaus (2026-11-20): doğrudan yerel çözünürlükte çekilir
        private const int RenderScale = 3; // mantıksal 640×360 → 1920×1080

        /// <summary>Komut satırı için: önce Main sahnesini kurar, sonra görüntüleri alır.</summary>
        public static void RunAfterSetup()
        {
            if (!MainSceneSetup.Build() || !Run())
            {
                EditorApplication.Exit(1);
            }
        }

        [MenuItem("MarsRomantik/QA ekran görüntüleri")]
        public static void RunFromMenu()
        {
            // Run yeni boş sahne açar: açık sahnedeki kaydedilmemiş değişiklikler sorulmadan gitmesin (gözden geçirme E1).
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("QA ekran görüntüleri", "Play modundan çıkın.", "Tamam");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }
            if (!Run())
            {
                EditorUtility.DisplayDialog("QA ekran görüntüleri", "Görüntüler alınamadı; konsola bakın.", "Tamam");
            }
        }

        /// <summary>Görüntüleri alır; palet ya da malzeme yoksa false döner.</summary>
        public static bool Run()
        {
            var palette = AssetDatabase.LoadAssetAtPath<TilePalette>(MainSceneSetup.PalettePath);
            var material = AssetDatabase.LoadAssetAtPath<Material>(MainSceneSetup.MaterialPath);
            if (palette == null || material == null)
            {
                Debug.LogError("QA: palet ya da malzeme yok; önce Main sahnesi kurulmalı.");
                return false;
            }

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Directory.CreateDirectory(OutputFolder);

            // Yeni sahne bellekteki varlıkları boşaltabilir; diskten yeniden alınır.
            palette = AssetDatabase.LoadAssetAtPath<TilePalette>(MainSceneSetup.PalettePath);
            material = AssetDatabase.LoadAssetAtPath<Material>(MainSceneSetup.MaterialPath);

            var mapObject = new GameObject("Map");
            var view = mapObject.AddComponent<MapView>();
            view.Configure(palette, material, 1f);
            CellMap map = SampleMaps.CreateShowcase();
            view.Rebuild(map);

            // Eldeki karo gibi havada duran bir karo ve konulabilir hücre halkaları.
            var highlight = mapObject.AddComponent<Game.Play.FrontierHighlightView>();
            highlight.Show(map);
            var grid = mapObject.AddComponent<Game.Play.PlanetGridView>();
            grid.Refresh(map);
            var stars = mapObject.AddComponent<Game.Play.StarfieldView>();
            stars.Show(material);

            var cameraObject = new GameObject("QA kamerası");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = BauhausPalette.Background;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.allowHDR = false;
            camera.allowMSAA = true;
            Face(camera, view, map.StartCell);

            if (LookOnly)
            {
                CaptureLookOptions(camera, view, palette, material);
                return true;
            }

            Capture(camera, Game.Play.CameraController.DefaultMinSize, "1-en-yakin");
            Capture(camera, MainSceneSetup.CameraOrthographicSize, "2-varsayilan");
            Capture(camera, Game.Play.CameraController.DefaultMaxSize, "3-en-uzak");
            // Oyun başı süzülüşü (Ege, 2026-11-24): uzaktan yaklaşma, üç an.
            {
                Vector2 home = Game.Play.CameraMath.FacePoint(view.transform.TransformDirection(view.CellNormal(map.StartCell)));
                float frame = Game.Play.CameraMath.PlanetFrameSize(view.PlanetRadius, 16f / 9f);
                var from = new Vector3(home.x - Game.Play.CameraController.IntroDriftDegrees, home.y + Game.Play.CameraController.IntroTiltDegrees,
                    frame * Game.Play.CameraController.IntroDistance);
                var to = new Vector3(home.x, home.y, MainSceneSetup.CameraOrthographicSize);
                foreach (float u in new[] { 0f, 0.5f, 0.85f })
                {
                    Vector3 pose = Game.Play.CameraMath.IntroPose(u, from, to);
                    camera.transform.rotation = Game.Play.CameraMath.OrbitRotation(pose.x, pose.y);
                    camera.transform.position = -camera.transform.forward * 40f;
                    Capture(camera, pose.z, "21-acilis-" + Mathf.RoundToInt(u * 100f));
                }
                Face(camera, view, map.StartCell);
            }
            // 16:9 dışı pencere oranı (hafıza notu: 16:9 çekimler oran hatalarını gizler).
            Capture(camera, MainSceneSetup.CameraOrthographicSize, "12-oran-4-3", width: PixelDisplay.DefaultHeight * 4 / 3);

            // Gezegenin genel görüntüsü: neredeyse dolu 96 ve 216 hücrelik gezegen (uyum arayan basit oyuncu, büyük deste).
            CellMap halfMap = Game.Play.PlacementController.BuildDemoMap(Core.Play.GameConfig.Default, Game.Play.PlacementController.DefaultSeed, 40);
            view.Rebuild(halfMap);
            highlight.Show(halfMap);
            grid.Refresh(halfMap);
            Face(camera, view, halfMap.StartCell);
            Capture(camera, Game.Play.CameraMath.PlanetFrameSize(view.PlanetRadius, 16f / 9f), "18-gezegen-96-yarim");
            for (int border = 0; border <= 3; border++) // karo sınırı seçenekleri (2026-12-03)
            {
                StylePrototype.TileBorder = border;
                view.Rebuild(halfMap);
                Capture(camera, Game.Play.CameraMath.PlanetFrameSize(view.PlanetRadius, 16f / 9f), "28-sinir-" + border);
            }
            StylePrototype.Reset();
            foreach (int size in new[] { 1, 2, 3 }) // 24: ilk küçük gezegen (2026-11-25)
            {
                CellMap planetMap = Game.Play.PlacementController.BuildDemoMap(Core.Play.GameConfig.Default.WithPlanet(size, 400),
                    Game.Play.PlacementController.DefaultSeed, Core.Grid.Planet.CellCountFor(size) - 8);
                view.Rebuild(planetMap);
                highlight.Show(planetMap);
                grid.Refresh(planetMap);
                Face(camera, view, planetMap.StartCell);
                // Küçük gezegen (18 hücre) köşeli: köşeleri yarıçaptan taşar, biraz daha uzaktan (kesilmesin).
                Capture(camera, Game.Play.CameraMath.PlanetFrameSize(view.PlanetRadius, 16f / 9f) * (size == 1 ? 1.25f : 1f),
                    "18-gezegen-" + Core.Grid.Planet.CellCountFor(size));
            }
            view.Rebuild(map);
            grid.Refresh(map);

            // Yerleştirme halkası (Ege, 2026-11-19): karo indiği an hücreden genişleyen halka, yarı yolda donmuş.
            CellCoord burstCell = map.StartCell.Neighbor(CellEdge.UpperRight);
            Mesh burstMesh = Game.Play.MapEffects.BuildBurstMesh(view.ShapeOf(burstCell));
            var burstObject = new GameObject("QA halka", typeof(MeshFilter), typeof(MeshRenderer));
            burstObject.transform.SetParent(mapObject.transform, false);
            burstObject.GetComponent<MeshFilter>().sharedMesh = burstMesh;
            burstObject.GetComponent<MeshRenderer>().sharedMaterial = material;
            view.PlaceOnCell(burstObject.transform, burstCell, palette.Thickness + 0.03f, 1f);
            float burstScale = Game.Play.MapEffects.BurstAt(0.35f, 1f).scale;
            burstObject.transform.localScale = new Vector3(burstScale, 1f, burstScale);
            Face(camera, view, burstCell);
            Capture(camera, MainSceneSetup.CameraOrthographicSize, "19-yerlestirme-halkasi");
            Object.DestroyImmediate(burstObject);
            Object.DestroyImmediate(burstMesh);
            Face(camera, view, map.StartCell);

            // Her tipin tek tipli karosu yakından: sembol ve desen okunuyor mu (başlangıç hücresi ve çevresi).
            view.Clear();
            CellCoord typesCenter = map.StartCell;
            var typeCells = new[] { typesCenter, typesCenter.Neighbor(CellEdge.Base), typesCenter.Neighbor(CellEdge.LowerLeft),
                typesCenter.Neighbor(CellEdge.UpperLeft), typesCenter.Neighbor(CellEdge.UpperRight), typesCenter.Neighbor(CellEdge.LowerRight),
                typesCenter.Neighbor(CellEdge.UpperRight).Neighbor(CellEdge.UpperLeft) };
            int column = 0;
            foreach (EdgeType type in new[] { EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square,
                         EdgeType.Cross, EdgeType.Bolt, EdgeType.Track })
            {
                view.SetTile(typeCells[column], type == EdgeType.Track
                    ? new Tile(EdgeType.Track, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Track, EdgeType.Neutral)
                    : Tile.Uniform(type));
                column++;
            }
            Face(camera, view, typesCenter);
            highlight.ReleaseResources();
            grid.ReleaseResources();
            Capture(camera, 4f, "4-tipler");

            // Hat kısıtı: elde Batı'ya hat bakan karo; hattın hat olmayan kenara baktığı hücreler kapalı (⊘).
            view.Clear();
            var trackWest = new Tile(EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Track, EdgeType.Neutral);
            var session = new Core.Play.PlacementSession(new Core.Play.FixedTileSource(trackWest));
            session.Map.TryPlace(session.Map.StartCell.Neighbor(CellEdge.LowerLeft), Tile.Uniform(EdgeType.Circle));
            view.Rebuild(session.Map);
            highlight.Show(session.Map, session);
            Capture(camera, Game.Play.CameraController.DefaultMinSize, "5-hat-kisiti");
            highlight.ReleaseResources();

            // Uyum ışıldaması: el, başlangıç karosuna (kenar 0) ve Daire karosuna (kenar 1) komşu hücrenin üstünde; tabanı
            // Nötr, sol altı Daire: iki kenar da uyumlu yanar.
            view.Clear();
            var glowMap = new CellMap();
            CellCoord glowCell = glowMap.StartCell.Neighbor(CellEdge.Base);
            // Daire karosu, el hücresinin sol alt komşusu (kenar 1); karşı kenarı 2.
            glowMap.TryPlace(glowCell.Neighbor(CellEdge.LowerLeft), Tile.Uniform(EdgeType.Circle));
            view.Rebuild(glowMap);
            var hand = new Tile(EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Triangle, EdgeType.Triangle);
            var handObject = new GameObject("QA eldeki karo", typeof(MeshFilter), typeof(MeshRenderer));
            handObject.transform.SetParent(mapObject.transform, false);
            view.PlaceOnCell(handObject.transform, glowCell, 0.18f, 1f);
            Face(camera, view, glowCell);
            handObject.GetComponent<MeshFilter>().sharedMesh = view.GetTileMesh(hand, glowCell); // hücreye biçimlenmiş
            handObject.GetComponent<MeshRenderer>().sharedMaterial = material;
            var glow = mapObject.AddComponent<Game.Play.EdgeGlowView>();
            glow.Show(glowCell, glowMap.GetEdgeFits(glowCell, hand), palette.Thickness + 0.18f + 0.006f);
            Capture(camera, Game.Play.CameraController.DefaultMinSize, "8-isildama");
            glow.ReleaseResources();
            Object.DestroyImmediate(handObject);

            // Enerji: A'nın Şimşeği B'ninkiyle uyumlu; A'daki Üçgen grubu C'ye uzanır, ikisi de işaretli; Kare de.
            // Şimşek grubu skora girmediği için işaretsiz; D'deki Artı grubu enerjisiz, işaretsiz.
            view.Clear();
            var energyMap = new CellMap();
            CellCoord energyA = energyMap.StartCell.Neighbor(CellEdge.UpperRight);
            energyMap.TryPlace(energyA, new Tile(EdgeType.Square, EdgeType.Neutral, EdgeType.Triangle, EdgeType.Bolt, EdgeType.Neutral));
            energyMap.TryPlace(energyA.Neighbor(CellEdge.UpperRight), new Tile(EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral,
                EdgeType.Neutral, EdgeType.Bolt));
            energyMap.TryPlace(energyA.Neighbor(CellEdge.UpperLeft), new Tile(EdgeType.Neutral, EdgeType.Triangle, EdgeType.Neutral,
                EdgeType.Neutral, EdgeType.Neutral));
            energyMap.TryPlace(energyMap.StartCell.Neighbor(CellEdge.UpperLeft), new Tile(EdgeType.Cross, EdgeType.Neutral, EdgeType.Neutral,
                EdgeType.Cross, EdgeType.Cross));
            view.Rebuild(energyMap);
            Face(camera, view, energyA);
            var energy = mapObject.AddComponent<Game.Play.EnergyView>();
            energy.Refresh(energyMap);
            Capture(camera, Game.Play.CameraController.DefaultMinSize, "11-enerji");
            energy.ReleaseResources();
            Object.DestroyImmediate(energy);

            // Oyun sonu paneli: arayüz kamerası gibi düz bakan, 1 birim = 1 piksel kamerayla.
            view.Clear();
            var panelBuffer = new MeshBuffer();
                        var endedSession = new Core.Play.PlacementSession(new Core.Play.TileDeck(Game.Play.PlacementController.DefaultSeed,
                Core.Play.GameConfig.Default));
            for (int move = 0; move < 12 && endedSession.HasHand; move++)
            {
                foreach (CellCoord cell in endedSession.Map.GetFrontierSorted())
                {
                    if (endedSession.TryPlaceHand(cell) == Core.Map.PlacementResult.Ok)
                    {
                        break;
                    }
                }
            }
            endedSession.EndGame();
            Game.Play.HudView.AddMenu(panelBuffer, Game.Play.HudView.MuteDetails(Game.Play.HudView.Lines(endedSession, false, 0)),
                Game.Play.HudView.Buttons(endedSession, false), Game.Play.HudButton.None, null, 2, -1, true); // oyundaki gibi
            var panelMesh = panelBuffer.ToMesh("QA paneli");
            var panelObject = new GameObject("QA paneli", typeof(MeshFilter), typeof(MeshRenderer)) { layer = Game.Play.HudView.UiLayer };
            panelObject.transform.position = new Vector3(0f, -500f, 0f);
            panelObject.GetComponent<MeshFilter>().sharedMesh = panelMesh;
            var panelMaterial = new Material(material); // arayüz renkleri (mürekkep ve kâğıt yer değiştirir)
            BauhausPalette.ApplyUi(panelMaterial);
            panelObject.GetComponent<MeshRenderer>().sharedMaterial = panelMaterial;
            var uiCameraObject = new GameObject("QA arayüz kamerası");
            var uiCamera = uiCameraObject.AddComponent<Camera>();
            uiCamera.orthographic = true;
            uiCamera.cullingMask = 1 << Game.Play.HudView.UiLayer;
            uiCamera.clearFlags = CameraClearFlags.SolidColor;
            uiCamera.backgroundColor = BauhausPalette.Background;
            uiCamera.nearClipPlane = 0.1f;
            uiCamera.farClipPlane = 20f;
            uiCameraObject.transform.position = new Vector3(0f, -500f, -10f);
            CaptureFlat(uiCamera, "7-oyun-sonu");
            Object.DestroyImmediate(panelObject);
            Object.DestroyImmediate(panelMesh);
            Object.DestroyImmediate(panelMaterial);

            // Oyun sürerken arayüz: sol altta ipucu, sağ altta kalan karo ve sıradaki iki karo (gerçek HudView).
            var playObject = new GameObject("QA oyun");
            playObject.AddComponent<MapView>().Configure(palette, material, 1f);
            var playController = playObject.AddComponent<Game.Play.PlacementController>();
            // Önizleme karoları oyun kamerasının açısıyla (55°) çizilir; QA kamerası onun yerine geçer.
            playController.Configure(camera, null, Game.Play.PlacementController.DefaultSeed);
            playController.Begin(new Core.Play.TileDeck(Game.Play.PlacementController.DefaultSeed, Core.Play.GameConfig.Default));
            var hudObject = new GameObject("QA arayüz");
            hudObject.transform.position = new Vector3(0f, -500f, 0f);
            var hud = hudObject.AddComponent<Game.Play.HudView>();
            hud.Configure(playController, null, material);
            hud.Bind();
            // Eğik önizleme derinlikte yer kaplar: HudView'in kendi arayüz kamerası gibi uzaktan bak.
            uiCameraObject.transform.position = new Vector3(0f, -500f, -100f);
            uiCamera.farClipPlane = 200f;
            CaptureFlat(uiCamera, "9-arayuz");
            Game.Play.PointerInput.TouchSeen = true; // dokunmatik arayüz (2026-12-07): Rotate düğmesi
            hud.TickHover();
            CaptureFlat(uiCamera, "34-dokunmatik");
            Game.Play.PointerInput.TouchSeen = false;
            hud.TickHover();
            hud.TogglePause();
            CaptureFlat(uiCamera, "10-menu");
            hud.Press(Game.Play.HudButton.Controls); // kontroller kartı (2026-12-07)
            CaptureFlat(uiCamera, "32-kontroller");
            hud.Back();
            hud.TogglePause();

            // Ana menü, ayarlar ve rekorlar (örnek tabloyla; oyuncunun gerçek rekorlarına dokunulmaz).
            var sampleScores = new Core.Play.MemoryHighScoreStore();
            sampleScores.SaveTable(new[]
            {
                new Core.Play.HighScoreEntry(118, 1, 131, "2026-11-17"),
                new Core.Play.HighScoreEntry(97, 2, 112, "2026-11-16"),
                new Core.Play.HighScoreEntry(64, 3, 80, "2026-11-15"),
            });
            sampleScores.Save(new Core.Play.HighScore(118, 1));
            playController.HighScores = sampleScores;
            hud.SetMenuDemo(true); // arkada örnek koloni (oyunda her zaman)
            hud.ShowMainMenu();
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "14-ana-menu");
            // Günlük gezegen (2026-12-03): Globle 2 açık, dün oynanmış (seri); düğme ve günlük oyunun sonu.
            Game.Play.LevelProgress savedProgress = Game.Play.LevelProgress.Current;
            Game.Play.DailyRecord savedDaily = Game.Play.DailyRecord.Current;
            Game.Play.LevelProgress.Current = new Game.Play.LevelProgress(new Game.Play.MemorySettingsStore());
            Game.Play.LevelProgress.Current.Complete(1);
            Game.Play.LevelProgress.Current.Select(1);
            Game.Play.DailyRecord.Current = new Game.Play.DailyRecord(new Game.Play.MemorySettingsStore());
            Game.Play.DailyRecord.Current.Submit(20261202, 3900);
            playController.DailyDayOverride = 20261203;
            hud.ShowMainMenu();
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "29-gunluk-menu");
            hud.SetMenuDemo(false);
            hud.Press(Game.Play.HudButton.Daily);
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "29-gunluk-oyun");
            for (int move = 0; move < 30 && playController.Session.HasHand; move++)
            {
                bool placed = false;
                foreach (CellCoord cell in playController.Session.Map.GetFrontierSorted())
                {
                    if (playController.Session.TryPlaceHand(cell) == Core.Map.PlacementResult.Ok)
                    {
                        placed = true;
                        break;
                    }
                }
                if (!placed && !playController.Session.TrySendHandToBottom())
                {
                    break;
                }
            }
            playController.Session.EndGame();
            hud.SkipGameOverDrop();
            CaptureFlat(uiCamera, "29-gunluk-sonu");
            playController.LeaveDaily();
            playController.DailyDayOverride = 0;

            // Gezegen zinciri (2026-12-07): temalı ilk gezegen, kaplanınca kutu, temalı ikinci gezegen, zincir sonu.
            Core.Play.GameConfig chainFirst = Game.Play.LevelProgress.ConfigFor(Core.Play.GameConfig.Default, 1);
            int chainSeed = 1;
            while (chainSeed < 400 && !Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher,
                       Core.Play.PlanetChain.SeedFor(chainSeed, 1), chainFirst).PlanetFull)
            {
                chainSeed++;
            }
            typeof(Game.Play.PlacementController).GetField("seed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(playController, chainSeed);
            playController.ChainScores = new Core.Play.MemoryHighScoreStore();
            Game.Play.LevelProgress chainProgress = Game.Play.LevelProgress.Current;
            Game.Play.LevelProgress.Current = new Game.Play.LevelProgress(new Game.Play.MemorySettingsStore());
            Game.Play.LevelProgress.Current.Complete(1); // zincir Globle 1'den sonra açılır
            hud.ShowMainMenu();
            hud.Press(Game.Play.HudButton.Chain);
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "30-zincir-1");
            Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher, Core.Play.PlanetChain.SeedFor(chainSeed, 1), chainFirst, playController.Session);
            hud.SkipGameOverDrop();
            CaptureFlat(uiCamera, "30-zincir-kaplandi");
            hud.Press(Game.Play.HudButton.ChainNext);
            for (int move = 0; move < 25 && playController.Session.HasHand; move++)
            {
                foreach (CellCoord cell in playController.Session.Map.GetFrontierSorted())
                {
                    if (playController.Session.TryPlaceHand(cell) == Core.Map.PlacementResult.Ok)
                    {
                        break;
                    }
                }
            }
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "30-zincir-2");
            hud.UpdateIdleHint(0f); // takılınca ipucu (QoL, 2026-12-08): süre dolunca uygun yerde ok
            hud.UpdateIdleHint(Game.Play.IdleHint.IdleSeconds + 1f);
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "38-takilinca-ipucu");
            // Büyük arayüz (QoL, 2026-12-08): aynı sahne, Game UI size: Large.
            Game.Play.GameSettings.Current.Set(Game.Play.GameSetting.LargeUi, true);
            hud.TickHover();
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "41-buyuk-arayuz");
            Game.Play.GameSettings.Current.Set(Game.Play.GameSetting.LargeUi, false);
            hud.TickHover();
            // Düğme ipucu (UX, 2026-12-08): imleç Undo'nun ve Skip'in üstünde bekliyor.
            foreach (Game.Play.HudButton tipButton in new[] { Game.Play.HudButton.Undo, Game.Play.HudButton.SendToBottom })
            {
                hud.SimulateHover(tipButton);
                hud.UpdateButtonTip(0f);
                hud.UpdateButtonTip(1f);
                CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud,
                    "42-dugme-ipucu-" + (tipButton == Game.Play.HudButton.Undo ? "undo" : "skip"));
            }
            hud.SimulateHover(Game.Play.HudButton.None);
            hud.UpdateButtonTip(2f);
            // Bölge bilgisi (QoL, 2026-12-08): imleç son konan karonun üstünde bekliyor.
            playController.HoverAt(playController.MapView.Layout.CellToWorld(playController.Session.LastPlacedCell));
            hud.UpdatePatchInfo(0f);
            hud.UpdatePatchInfo(1f);
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "39-bolge-bilgisi");
            // Eğik perspektif kamera (Ege, 2026-12-08: "isometrik bir 3d yapı"): oyunun varsayılan görünümü, yakın ve uzak.
            {
                CellCoord lastCell = playController.Session.LastPlacedCell;
                Vector3 lastNormal = playController.MapView.transform.TransformDirection(playController.MapView.CellNormal(lastCell));
                float radius = playController.MapView.PlanetRadius * playController.MapView.transform.lossyScale.x;
                Vector3 keepPosition = camera.transform.position;
                Quaternion keepRotation = camera.transform.rotation;
                float keepFar = camera.farClipPlane;
                var sizes = new[] { MainSceneSetup.CameraOrthographicSize, Game.Play.CameraController.DefaultMinSize,
                    Game.Play.CameraMath.PlanetFrameSize(radius, 16f / 9f) };
                string[] names = { "43-egik-kamera", "43-egik-kamera-yakin", "43-egik-kamera-gezegen" };
                for (int i = 0; i < sizes.Length; i++)
                {
                    PoseTilted(camera, lastNormal, radius, sizes[i]);
                    CaptureComposite(camera, uiCamera, sizes[i], hud, names[i]);
                }
                // Karonun hücreye bükümü (Ege, 2026-12-08: "slight bend"): karşılaştırma.
                MapView playView = playController.MapView;
                foreach (float bend in new[] { 0.6f, 0.75f, CellShape.DefaultTileBend })
                {
                    CellShape.TileBend = bend;
                    playView.ReleaseResources();
                    playView.Rebuild(playController.Session.Map);
                    playView.GetComponent<Game.Play.PlanetGridView>().Refresh(playController.Session.Map);
                    PoseTilted(camera, lastNormal, radius, Game.Play.CameraController.DefaultMinSize);
                    CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize, hud, "44-bukum-" + Mathf.RoundToInt(bend * 100f));
                }
                CellShape.TileBend = CellShape.DefaultTileBend;
                playView.ReleaseResources();
                playView.Rebuild(playController.Session.Map);
                playView.GetComponent<Game.Play.PlanetGridView>().Refresh(playController.Session.Map);
                camera.orthographic = true;
                camera.farClipPlane = keepFar;
                camera.transform.SetPositionAndRotation(keepPosition, keepRotation);
            }
            playController.Session.EndGame();
            hud.SkipGameOverDrop();
            CaptureFlat(uiCamera, "30-zincir-sonu");
            hud.Press(Game.Play.HudButton.ViewPlanet); // oyun sonunda gezegene bakma (QoL, 2026-12-08)
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "37-gezegene-bak");
            hud.Press(Game.Play.HudButton.ViewPlanet);
            CaptureFlat(uiCamera, "37-oyun-sonu-dugmeler");
            playController.LeaveDaily();
            playController.ChainScores = null;
            Game.Play.LevelProgress.Current = chainProgress;
            Game.Play.LevelProgress.Current = savedProgress;
            Game.Play.DailyRecord.Current = savedDaily;
            hud.SetMenuDemo(true);
            hud.ShowMainMenu();
            hud.Press(Game.Play.HudButton.Settings);
            CaptureFlat(uiCamera, "15-ayarlar");
            hud.Back();
            hud.Press(Game.Play.HudButton.HighScores);
            CaptureFlat(uiCamera, "16-rekorlar");
            // Başarımlar (2026-12-07): üçü kazanılmış örnek.
            Game.Play.AchievementBook savedBook = Game.Play.AchievementBook.Current;
            Game.Play.AchievementBook.Current = new Game.Play.AchievementBook(new Game.Play.MemorySettingsStore());
            Game.Play.AchievementBook.Current.Unlock(new Core.Play.GameStats(1, true, 900, 3, 4, 1, 0, 0, 0));
            hud.Press(Game.Play.HudButton.Achievements);
            CaptureFlat(uiCamera, "31-basarimlar");
            hud.Back();
            Game.Play.AchievementBook.Current = savedBook;
            // İstatistik sayfası (QoL, 2026-12-08): örnek iki oyun.
            Game.Play.PlayerStats savedStats = Game.Play.PlayerStats.Current;
            Game.Play.PlayerStats.Current = new Game.Play.PlayerStats(new Game.Play.MemorySettingsStore());
            Game.Play.PlayerStats.Current.Record(new Core.Play.GameStats(1, true, 900, 3, 4, 1, 5, 2, 0), 23, 14);
            Game.Play.PlayerStats.Current.Record(new Core.Play.GameStats(2, false, 1400, 6, 2, 2, 7, 0, 0), 61, 22);
            hud.Press(Game.Play.HudButton.Stats);
            CaptureFlat(uiCamera, "40-istatistik");
            hud.Back();
            Game.Play.PlayerStats.Current = savedStats;
            hud.Back();
            hud.SetMenuDemo(false);
            hud.Press(Game.Play.HudButton.Play);
            playController.HighScores = null;
            if (MotionOnly)
            {
                CaptureMotion(camera, playController); // yalnızca hareket videoları (2026-11-26)
                goto Cleanup;
            }
            // Yeni oyuncunun ilk oyunu (2026-11-25): 18 hücrelik küçük gezegen, oyunun açılış yakınlığında ve en yakında.
            Face(camera, playController.MapView, playController.Session.Map.StartCell);
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "23-kucuk-gezegen");
            CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize, hud, "23b-kucuk-gezegen-yakin");
            // Küçük gezegen oyun ortasında (görev rozetleri, sayaç) ve kaplanınca "Globle 2 unlocked!" ekranı: Uyumcu botu
            // gezegeni kaplayan ilk tohumda oyunun kendi oturumunu oynar.
            {
                Core.Play.GameConfig small = Game.Play.LevelProgress.ConfigFor(Core.Play.GameConfig.Default, 1);
                int coverSeed = 1;
                while (coverSeed < 400 && !Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher, coverSeed, small).PlanetFull)
                {
                    coverSeed++;
                }
                var seedField = typeof(Game.Play.PlacementController).GetField("seed",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                object oldSeed = seedField.GetValue(playController);
                seedField.SetValue(playController, coverSeed);
                playController.Begin();
                Core.Play.PlacementSession smallSession = playController.Session;
                int half = 0;
                void Middle(Core.Play.MoveReport r)
                {
                    if (++half == 11)
                    {
                        playController.MapView.Rebuild(smallSession.Map);
                        hud.Bind();
                        Face(camera, playController.MapView, r.Cell);
                        CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "23c-kucuk-gezegen-orta");
                    }
                }
                smallSession.MoveCompleted += Middle;
                Core.Sim.BotSimulation.Play(Core.Sim.BotKind.Matcher, coverSeed, small, smallSession);
                smallSession.MoveCompleted -= Middle;
                playController.MapView.Rebuild(smallSession.Map);
                hud.Bind();
                hud.ShowConfettiAt(0.7f);
                CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "23d-kucuk-gezegen-bitti");
                hud.ShowConfettiAt(100f);
                // "Play Globle 2": yeni gezegen, karşılama şeridi görünür anda.
                hud.Press(Game.Play.HudButton.PlayNextLevel);
                hud.ShowBanner(Game.Play.HudView.WelcomeText(2), -0.5f);
                Face(camera, playController.MapView, playController.Session.Map.StartCell);
                CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "23e-globle-2-hosgeldin");
                seedField.SetValue(playController, oldSeed);
                Game.Play.LevelProgress.Current = new Game.Play.LevelProgress(new Game.Play.MemorySettingsStore());
            }

            // Karo azaldı (UI turu, 2026-11-29): sayaç mercan zeminde; haklar bitmiş, Skip bedeli yazıyor.
            playController.Begin(new Core.Play.TileDeck(Game.Play.PlacementController.DefaultSeed, Core.Play.GameConfig.Default), 0);
            Core.Play.PlacementSession lowSession = playController.Session;
            while (lowSession.HasHand && lowSession.TilesLeft > 4)
            {
                bool placedLow = false;
                foreach (CellCoord cell in lowSession.Map.GetFrontierSorted())
                {
                    if (lowSession.TryPlaceHand(cell) == Core.Map.PlacementResult.Ok)
                    {
                        placedLow = true;
                        break;
                    }
                }
                if (!placedLow && !lowSession.TrySendHandToBottom())
                {
                    break;
                }
            }
            playController.MapView.Rebuild(lowSession.Map);
            hud.Bind();
            Face(camera, playController.MapView, lowSession.Map.StartCell);
            CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "26-az-karo");

            // Bukalemun (yıldız) karo (2026-12-03): kutuda sırada, elde hücrenin renklerini almış, konmuş, çevresi dolmuş.
            playController.Begin(new Core.Play.TileDeck(Game.Play.PlacementController.DefaultSeed, Core.Play.GameConfig.Default));
            Core.Play.PlacementSession starSession = playController.Session;
            void StarShot(string name, CellCoord look)
            {
                playController.MapView.SyncTiles(starSession.Map);
                hud.Bind();
                Face(camera, playController.MapView, look);
                CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize, hud, name);
            }
            CellCoord Best(System.Func<CellCoord, bool> allowed)
            {
                CellCoord best = default;
                int most = -1;
                foreach (CellCoord cell in starSession.Map.GetFrontierSorted())
                {
                    if (starSession.CheckHand(cell) == PlacementResult.Ok && allowed(cell)
                        && starSession.Map.OccupiedNeighborCount(cell) > most)
                    {
                        most = starSession.Map.OccupiedNeighborCount(cell);
                        best = cell;
                    }
                }
                return best;
            }
            while (!starSession.Hand.IsAdaptive)
            {
                if (starSession.TryPeekNext(0, out Tile upcoming) && upcoming.IsAdaptive)
                {
                    StarShot("27-yildiz-a-sirada", starSession.Map.StartCell);
                }
                if (starSession.TryPlaceHand(Best(_ => true)) != PlacementResult.Ok)
                {
                    starSession.RotateHandClockwise();
                }
            }
            CellCoord starCell = Best(c => starSession.Map.OccupiedNeighborCount(c) <= 3);
            playController.HoverAt(playController.MapView.Layout.CellToWorld(starCell));
            hud.SyncHover();
            StarShot("27-yildiz-b-elde", starCell);
            playController.PlaceAtHover();
            StarShot("27-yildiz-c-kondu", starCell);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                CellCoord side = starCell.Neighbor((CellEdge)i);
                for (int turn = 0; turn < 40 && !starSession.Map.IsOccupied(side) && starSession.HasHand; turn++)
                {
                    if (starSession.TryPlaceHand(side) == PlacementResult.Ok)
                    {
                        break;
                    }
                    starSession.RotateHandClockwise();
                    if (turn % 5 == 4)
                    {
                        starSession.TrySendHandToBottom();
                    }
                }
                if (i == 3)
                {
                    StarShot("27-yildiz-d-renk-aldi", starCell);
                }
            }
            StarShot("27-yildiz-e-cevresi-dolu", starCell);

            // Görev etiketleri ve açık kenar vurgusu (M3-4): görevli bir oyun, ilk etiketin üzerine gelinmiş.
            var questDeck = new Core.Play.TileDeck(Game.Play.PlacementController.DefaultSeed, Core.Play.GameConfig.Default);
            playController.Begin(questDeck, Core.Play.GameConfig.DefaultFreeSends, Core.Play.GameConfig.DefaultEnergyPercent,
                new Core.Play.QuestRules(Game.Play.PlacementController.DefaultSeed, chancePercent: 100, decayPercent: 100));
            Core.Play.PlacementSession questSession = playController.Session;
            for (int move = 0; move < 14 && questSession.HasHand; move++)
            {
                foreach (CellCoord cell in questSession.Map.GetFrontierSorted())
                {
                    if (questSession.TryPlaceHand(cell) == Core.Map.PlacementResult.Ok)
                    {
                        break;
                    }
                }
            }
            playController.MapView.Rebuild(questSession.Map);
            hud.Bind(); // harita yeniden kuruldu: arayüz önizleme karolarını yeni mesh'lerden alsın
            Face(camera, playController.MapView, questSession.Map.StartCell);
            CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.6f, hud, "13-gorevler");
            // Yakınlaştırmanın iki ucunda rozetler küreyi ne kadar örtüyor (Ege, 2026-11-22: kürenin görünürlüğü azalmasın).
            CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize, hud, "13a-gorevler-yakin");
            // Puan önizlemesi (2026-12-07): en çok puan getiren sınır hücresinin üstünde el ve "+n" etiketi.
            CellCoord bestCell = default;
            int bestPoints = -1;
            foreach (CellCoord cell in questSession.Map.GetFrontierSorted())
            {
                if (questSession.CheckHand(cell) == Core.Map.PlacementResult.Ok)
                {
                    int points = questSession.TryPreviewPlacement(cell, out Core.Play.PlacementPreview preview) ? preview.Points : 0;
                    if (points > bestPoints)
                    {
                        bestPoints = points;
                        bestCell = cell;
                    }
                }
            }
            if (bestPoints > 0)
            {
                playController.HoverCellDirect(bestCell);
                hud.TickHover();
                Face(camera, playController.MapView, bestCell);
                hud.TickHover();
                Debug.Log("QA puan önizlemesi: " + hud.ShownPointsLabel);
                CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize, hud, "33-puan-onizleme");
                // Sınır halkaları açıkken el (Ege, 2026-12-08: el ile halkanın çizgileri üst üste biniyordu): elin altındaki
                // hücrenin halkası gizli, komşu boş hücrelerinki görünür.
                var qaHighlight = playObject.GetComponent<Game.Play.FrontierHighlightView>();
                if (qaHighlight == null)
                {
                    qaHighlight = playObject.AddComponent<Game.Play.FrontierHighlightView>();
                }
                playController.Configure(camera, qaHighlight, Game.Play.PlacementController.DefaultSeed);
                qaHighlight.Show(questSession.Map, questSession);
                playController.ClearHover();
                playController.HoverCellDirect(bestCell);
                Debug.Log("QA el halkası gizli: " + !qaHighlight.IsMarkerVisible(bestCell));
                Capture(camera, Game.Play.CameraController.DefaultMinSize * 0.7f, "36-el-halka");
                playController.ClearHover();
                playController.Configure(camera, null, Game.Play.PlacementController.DefaultSeed);
                qaHighlight.ReleaseResources();
                Object.DestroyImmediate(qaHighlight);
            }
            CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMaxSize, hud, "13b-gorevler-uzak");

            // Cila (2026-11-25): karonun üstünden yükselen puan (seride "x4") ve gezegen eşiği şeridi, konfetiyle.
            hud.ShowRewardForQa(new Game.Play.RewardEvent(questSession.Map.StartCell, 45, 3, 4, false, 50, false), 0.35f);
            hud.ShowConfettiAt(0.6f);
            CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.6f, hud, "22-odul");
            hud.ShowConfettiAt(100f);

            // Görev getiren karonun işareti: aynı sahne, beş prototip (Ege, 2026-11-26) ve bugünkü rozet (0).
            questSession.Quests.ScriptNext(3);
            questSession.ReplaceHand(new Tile(EdgeType.Square, EdgeType.Square, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral));
            playController.RefreshScene();
            CellCoord questCell = questSession.Map.StartCell;
            foreach (CellCoord cell in questSession.Map.GetFrontierSorted())
            {
                // Görev bozmayan, ortaya yakın bir hücre (QUEST BREAKER yazısı sahneyi kapatmasın).
                if (questSession.CheckHand(cell) == Core.Map.PlacementResult.Ok
                    && questSession.TryPreviewPlacement(cell, out Core.Play.PlacementPreview preview) && !preview.BreaksQuest && !preview.FinishesQuest)
                {
                    questCell = cell;
                    break;
                }
            }
            playController.MapView.Rebuild(questSession.Map);
            hud.Bind();
            Face(camera, playController.MapView, questCell);
            foreach (int style in new[] { 0, 14 }) // 14: seçilen D5 balonu (2026-11-26)
            {
                StylePrototype.QuestTileStyle = style;
                playController.HoverAt(playController.MapView.Layout.CellToWorld(questCell));
                hud.SyncHover();
                CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.3f, hud, "24-gorev-karosu-" + style);
            }
            StylePrototype.QuestTileStyle = StylePrototype.DefaultQuestTileStyle;

            // Görev tamamlandı (2026-11-26): yazı ve patlama, sonra karolar desteye uçar.
            playController.HoverAt(new Vec3(0, 0, 0));
            hud.ShowQuestFxForQa(questCell, 5, 0.25f);
            CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.6f, hud, "25-gorev-tamam-a");
            hud.ShowQuestFxForQa(questCell, 5, 0.95f);
            CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.6f, hud, "25-gorev-tamam-b");
            hud.ShowQuestFxForQa(questCell, 5, 100f);

            // QUEST FINISHER: oyunu görevi bitirecek bir hamle bulunana dek sürdür; el o hücrede, tıklamadan önce.
            bool finisherFound = false;
            CellCoord finisherCell = default;
            for (int move = 0; move < 80 && questSession.HasHand && !finisherFound; move++)
            {
                foreach (CellCoord cell in questSession.Map.GetFrontierSorted())
                {
                    for (int turn = 0; turn < 6 && !finisherFound; turn++)
                    {
                        if (questSession.TryPreviewPlacement(cell, out Core.Play.PlacementPreview finisherPreview) && finisherPreview.FinishesQuest)
                        {
                            finisherFound = true;
                            finisherCell = cell;
                            break;
                        }
                        questSession.RotateHandClockwise();
                    }
                    if (finisherFound)
                    {
                        break;
                    }
                }
                if (!finisherFound)
                {
                    foreach (CellCoord cell in questSession.Map.GetFrontierSorted())
                    {
                        if (questSession.TryPlaceHand(cell) == Core.Map.PlacementResult.Ok)
                        {
                            break;
                        }
                    }
                }
            }
            if (finisherFound)
            {
                playController.MapView.Rebuild(questSession.Map);
                hud.Bind();
                Face(camera, playController.MapView, finisherCell);
                playController.HoverAt(playController.MapView.Layout.CellToWorld(finisherCell));
                hud.SyncHover();
                CaptureComposite(camera, uiCamera, MainSceneSetup.CameraOrthographicSize, hud, "17-quest-finisher");
            }
            else
            {
                Debug.LogWarning("QA: görevi bitiren hamle bulunamadı; 17-quest-finisher çekilmedi.");
            }
            CaptureTutorial(camera, uiCamera, hud, playController);
        Cleanup:
            hud.Unbind();
            hud.ReleaseResources();
            playController.ReleaseResources();
            Object.DestroyImmediate(hudObject);
            Object.DestroyImmediate(playObject);
            Object.DestroyImmediate(uiCameraObject);

            view.ReleaseResources();
            Object.DestroyImmediate(mapObject);
            Object.DestroyImmediate(cameraObject);
            Debug.Log("QA ekran görüntüleri kaydedildi: " + Path.GetFullPath(OutputFolder));
            return true;
        }

        // QA kamerası hücreye gezegenin dışından tam karşıdan bakar (oyundaki yörünge kamerası gibi).
        // Tutorial = ilk oyun (2026-11-25): Globle 1'in gerçek oyununda dersler yeri gelince; her dersin kartı çekilir.
        private static void CaptureTutorial(Camera camera, Camera uiCamera, Game.Play.HudView hud, Game.Play.PlacementController play)
        {
            Game.Play.LevelProgress.Current = new Game.Play.LevelProgress(new Game.Play.MemorySettingsStore());
            Game.Play.HudView.ForceGuide = true;
            try
            {
                hud.StartTutorial();
                var shots = new System.Collections.Generic.Dictionary<Core.Play.TutorialStep, string>
                {
                    [Core.Play.TutorialStep.Place] = "20-tutorial-1-koy",
                    [Core.Play.TutorialStep.Match] = "20-tutorial-2-renk",
                    [Core.Play.TutorialStep.Rotate] = "20-tutorial-3-dondur",
                    [Core.Play.TutorialStep.Turn] = "20-tutorial-4-cevir",
                    [Core.Play.TutorialStep.Perfect] = "20-tutorial-5-kusursuz",
                    [Core.Play.TutorialStep.Quest] = "20-tutorial-7-gorev",
                };
                CellCoord last = play.Session.Map.StartCell;
                void Last(Core.Play.MoveReport r) => last = r.Cell;
                play.Session.MoveCompleted += Last;
                Core.Play.PlacementSession session = play.Session;
                for (int guard = 0; guard < 40 && hud.InTutorial; guard++)
                {
                    Core.Play.TutorialStep step = hud.Tutorial.Step;
                    if (shots.TryGetValue(step, out string name))
                    {
                        shots.Remove(step);
                        play.MapView.Rebuild(session.Map);
                        hud.Bind();
                        CellCoord focus = hud.Tutorial.HasFocus ? hud.Tutorial.Focus : last;
                        if (hud.Tutorial.HasFocus)
                        {
                            play.ShowTutorialFocus(focus);
                        }
                        Face(camera, play.MapView, focus);
                        // 2026-12-09: önce ortada okunmayı bekleyen kart ("Click to continue"), sonra onaylanıp yerine oturmuş kart
                        // ve dersin gösterimi (imleç tıklarken).
                        hud.SetCardAge(3f);
                        CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.3f, hud, name + "-a-orta");
                        hud.SetCardAge(6f, Game.Play.HudView.CardMoveSeconds + 0.8f);
                        CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.3f, hud, name + "-b-yolda");
                        hud.SetCardAge(6f, Game.Play.HudView.CardMoveSeconds + 1.55f);
                        CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.3f, hud, name);
                    }
                    switch (step)
                    {
                        case Core.Play.TutorialStep.Rotate:
                            session.RotateHandClockwise();
                            hud.TickTutorial();
                            break;
                        case Core.Play.TutorialStep.Turn:
                            hud.Tutorial.OnTurned(1f);
                            hud.TickTutorial();
                            break;
                        case Core.Play.TutorialStep.Perfect:
                            PlaceMatching(hud, session, f => System.Array.TrueForAll(f, x => x == EdgeFit.Match));
                            break;
                        case Core.Play.TutorialStep.Quest:
                            PlaceMatching(hud, session, f => MatchesType(session, f, EdgeType.Square), true);
                            break;
                        default:
                            PlaceMatching(hud, session, f => MatchesType(session, f, EdgeType.Circle) || MatchesType(session, f, EdgeType.Triangle)
                                || MatchesType(session, f, EdgeType.Square), true);
                            break;
                    }
                }
                session.MoveCompleted -= Last;
                // Dersler bitti: kısa kutlama şeridi.
                play.MapView.Rebuild(session.Map);
                hud.Bind();
                Face(camera, play.MapView, last);
                hud.FinishCardAnimation();
                hud.ShowBanner(Game.Play.HudView.NeedsFinishBonus(session) ? Game.Play.HudView.GuideDoneText : Game.Play.HudView.GuideDoneFillText, -0.5f);
                hud.ShowConfettiAt(0.9f);
                CaptureComposite(camera, uiCamera, Game.Play.CameraController.DefaultMinSize * 1.3f, hud, "20-tutorial-9-son");
                hud.ShowConfettiAt(100f);
            }
            finally
            {
                Game.Play.HudView.ForceGuide = false;
            }
        }
        private static bool MatchesType(Core.Play.PlacementSession session, EdgeFit[] fits, EdgeType type)
        {
            for (int i = 0; i < fits.Length; i++)
            {
                if (fits[i] == EdgeFit.Match && session.Hand[(CellEdge)i] == type)
                {
                    return true;
                }
            }
            return false;
        }

        private static void PlaceMatching(Game.Play.HudView hud, Core.Play.PlacementSession session, System.Func<EdgeFit[], bool> wanted,
            bool anyIfNone = false)
        {
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                for (int r = 0; r < 5; r++)
                {
                    if (session.CheckHand(cell) == Core.Map.PlacementResult.Ok && wanted(session.GetHandEdgeFits(cell)))
                    {
                        session.TryPlaceHand(cell);
                        hud.TickTutorial();
                        return;
                    }
                    session.RotateHandClockwise();
                }
            }
            if (anyIfNone)
            {
                PlaceMatching(hud, session, _ => true);
                return;
            }
            Debug.LogWarning("QA tutorial: ders " + (hud.Tutorial != null ? hud.Tutorial.Step.ToString() : "-") + " için hamle bulunamadı");
        }

        /// <summary>Yalnızca görünüm seçeneklerini çeker (karo şekli, kalınlık, kamera eğimi; Ege 2026-12-08).</summary>
        public static bool LookOnly;

        /// <summary>Komut satırı: sahneyi kurar, yalnızca görünüm seçeneklerini çeker (QA-Captures/gorunum).</summary>
        public static void RunLookAfterSetup()
        {
            LookOnly = true;
            RunAfterSetup();
        }

        /// <summary>Kamera, hücrenin üstündeki yüzey noktasına bakarken ekranın yatay ekseninde eğilir (0: tepeden).</summary>
        // Oyundaki eğik kameranın pozu (CameraController.ApplyOrbit ile aynı hesap).
        private static void PoseTilted(Camera camera, Vector3 normal, float radius, float size)
        {
            Vector2 angles = Game.Play.CameraMath.FacePoint(normal);
            camera.orthographic = false;
            camera.orthographicSize = size;
            camera.fieldOfView = Game.Play.CameraMath.TiltedPose(Game.Play.CameraMath.OrbitRotation(angles.x, angles.y), size, radius,
                16f / 9f, Game.Play.CameraController.DefaultMaxSize, out Vector3 position, out Quaternion rotation);
            camera.transform.SetPositionAndRotation(position, rotation);
            camera.farClipPlane = 120f;
        }

        internal static void FaceTilted(Camera camera, MapView view, CellCoord cell, float tiltDegrees)
        {
            Face(camera, view, cell);
            Vector3 focus = view.transform.TransformPoint(view.CellToLocalPosition(cell));
            camera.transform.rotation = Quaternion.AngleAxis(-tiltDegrees, camera.transform.right) * camera.transform.rotation;
            camera.transform.position = focus - camera.transform.forward * 40f;
        }

        // Karolar arası boşluk beş farklı açıdan (Ege, 2026-12-09): neredeyse dolu gezegen, eğik kamera. Yönler küp yüzünün
        // ortasından (hücreler en düzenli) küp köşesine (en bozuk) uzanır. Görünen hücrelerin karo/hücre alanı oranı yazılır.
        private static void CaptureGapAngles(Camera camera, MapView view)
        {
            const int size = 2;
            CellMap full = Game.Play.PlacementController.BuildDemoMap(Core.Play.GameConfig.Default.WithPlanet(size, 400),
                Game.Play.PlacementController.DefaultSeed, Planet.CellCountFor(size) - 4);
            view.Rebuild(full);
            view.GetComponent<Game.Play.PlanetGridView>().Refresh(full);
            view.GetComponent<Game.Play.FrontierHighlightView>().Show(full);
            var directions = new[]
            {
                ("1-yuz-ortasi", new Vector3(1f, 0.13f, 0.07f)),
                ("2-yuz-kenari", new Vector3(1f, 0.5f, 0.2f)),
                ("3-kup-kenari", new Vector3(1f, 1f, 0.1f)),
                ("4-kup-koseye-yakin", new Vector3(1f, 0.8f, 0.6f)),
                ("5-kup-kosesi", new Vector3(1f, 1f, 1f)),
            };
            float radius = view.PlanetRadius * view.transform.lossyScale.x;
            var report = new System.Text.StringBuilder();
            float keepFar = camera.farClipPlane;
            foreach (var (name, direction) in directions)
            {
                Vector3 normal = view.transform.TransformDirection(direction.normalized);
                PoseTilted(camera, normal, radius, Game.Play.CameraController.DefaultMinSize);
                Capture(camera, Game.Play.CameraController.DefaultMinSize, "gorunum/aci-" + name, snap: false);
                // Görüntünün ortasındaki (yüzeyde 0,35 radyan içindeki) dolu hücrelerin kaplama oranı.
                float total = 0f, worst = 1f;
                int count = 0;
                for (int i = 0; i < Planet.CellCountFor(size); i++)
                {
                    var cell = new CellCoord(size, i);
                    if (!full.IsOccupied(cell) || Vector3.Angle(view.CellNormal(cell), direction) > 20f)
                    {
                        continue;
                    }
                    float ratio = ShapeArea(view.ShapeOf(cell).Inset(view.Palette.Gap)) / ShapeArea(CellShape.FromCell(view.Layout, cell));
                    total += ratio;
                    worst = Mathf.Min(worst, ratio);
                    count++;
                }
                report.AppendLine($"{name}: {count} karo, karo/hücre ortalama {(count > 0 ? total / count : 0f):0.000}, en az {worst:0.000}");
            }
            camera.orthographic = true;
            camera.farClipPlane = keepFar;
            File.WriteAllText(Path.Combine(OutputFolder, "gorunum", "aci-bosluk.txt"), report.ToString());
            Debug.Log("QA boşluk:\n" + report);
        }

        private static float ShapeArea(CellShape shape)
        {
            float area = 0f;
            for (int i = 0; i < 5; i++)
            {
                Vector3 a = shape.CornerBefore(i), b = shape.CornerBefore((i + 1) % 5);
                area += a.x * b.z - b.x * a.z;
            }
            return Mathf.Abs(area) * 0.5f;
        }

        private static void CaptureLookOptions(Camera camera, MapView view, TilePalette palette, Material material)
        {
            CellMap map = Game.Play.PlacementController.BuildDemoMap(Core.Play.GameConfig.Default.WithPlanet(2, 400),
                Game.Play.PlacementController.DefaultSeed, 60);
            CaptureGapAngles(camera, view);
            // Gezegenin kenarı yandan (Ege'nin görüntüsü, 2026-12-08): karolar gövdeye oturuyor mu, halka kesintisiz mi.
            {
                view.Rebuild(map);
                var limbGrid = view.GetComponent<Game.Play.PlanetGridView>();
                limbGrid.Refresh(map);
                var limbRings = view.GetComponent<Game.Play.FrontierHighlightView>();
                limbRings.Show(map);
                foreach (float tilt in new[] { 0f, 70f })
                {
                    FaceTilted(camera, view, map.GetFrontierSorted()[0], tilt);
                    Capture(camera, Game.Play.CameraController.DefaultMinSize, "gorunum/kenar-" + tilt);
                }
            }
            // Seviye renkleri (Ege, 2026-12-08): mor, turuncu, yeşil, mavi, kırmızı.
            for (int theme = 0; theme < Core.Play.PlanetChain.ThemeCount; theme++)
            {
                ChainTheme.Set(theme);
                BauhausPalette.Apply(material);
                camera.backgroundColor = BauhausPalette.Background;
                Face(camera, view, map.StartCell);
                Capture(camera, Game.Play.CameraMath.PlanetFrameSize(view.PlanetRadius, 16f / 9f), "gorunum/tema-" + theme);
            }
            ChainTheme.Set(-1);
            BauhausPalette.Apply(material);
            camera.backgroundColor = BauhausPalette.Background;
            var serialized = new SerializedObject(palette);
            float thickness = palette.Thickness;
            foreach (int shape in new[] { 0, 1, 2 })
            {
                StylePrototype.CellShapeStyle = shape;
                view.Configure(palette, material, 1f);
                view.Rebuild(map);
                Face(camera, view, map.StartCell);
                Capture(camera, Game.Play.CameraMath.PlanetFrameSize(view.PlanetRadius, 16f / 9f), "gorunum/sekil-" + shape + "-gezegen");
                Capture(camera, Game.Play.CameraController.DefaultMinSize, "gorunum/sekil-" + shape + "-yakin");
            }
            foreach (float t in new[] { 0.32f, 0.16f, 0.08f })
            {
                serialized.FindProperty("thickness").floatValue = t;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                view.Configure(palette, material, 1f);
                view.Rebuild(map);
                FaceTilted(camera, view, map.StartCell, 0f);
                Capture(camera, MainSceneSetup.CameraOrthographicSize, "gorunum/kalinlik-" + Mathf.RoundToInt(t * 100f));
                foreach (float tilt in new[] { 30f, 50f })
                {
                    FaceTilted(camera, view, map.StartCell, tilt);
                    Capture(camera, MainSceneSetup.CameraOrthographicSize, "gorunum/kalinlik-" + Mathf.RoundToInt(t * 100f) + "-egim-" + tilt);
                }
            }
            // Perspektif kamera: yüzeye yakın, eğik bakış (izometrik/3B deneme). Görüş yüksekliği ortografikle aynı.
            serialized.FindProperty("thickness").floatValue = 0.1f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            view.Configure(palette, material, 1f);
            view.Rebuild(map);
            camera.orthographic = false;
            foreach (float fov in new[] { 20f, 40f, 41f })
            {
                camera.fieldOfView = fov == 41f ? 40f : fov;
                float view2 = fov == 41f ? Game.Play.CameraController.DefaultMinSize : MainSceneSetup.CameraOrthographicSize;
                float distance = view2 / Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
                foreach (float tilt in new[] { 0f, 35f, 55f })
                {
                    FaceTilted(camera, view, map.StartCell, tilt);
                    Vector3 focus = view.transform.TransformPoint(view.CellToLocalPosition(map.StartCell));
                    camera.transform.position = focus - camera.transform.forward * distance;
                    Capture(camera, MainSceneSetup.CameraOrthographicSize, "gorunum/perspektif-" + fov + "-egim-" + tilt, snap: false);
                }
            }
            camera.orthographic = true;
            serialized.FindProperty("thickness").floatValue = thickness;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            StylePrototype.Reset();
        }

        /// <summary>Yalnızca hareket videolarının karelerini çeker (Unity -qaHareket).</summary>
        public static bool MotionOnly;

        /// <summary>Komut satırı: sahneyi kurar, yalnızca hareket videolarının karelerini çeker.</summary>
        public static void RunMotionAfterSetup()
        {
            MotionOnly = true;
            RunAfterSetup();
        }

        /// <summary>
        /// Hareket seçeneklerinin videoları (Ege, 2026-11-26: "baş döndürüyor; ease ekle, kısa videolarla seçeyim"): aynı girdi
        /// her seçenekte oynatılır, kareler QA-Captures/hareket altına yazılır (GIF'e scratchpad betiği çevirir).
        /// Gezegen: önce elle sürükleme (insan eli gibi düzensiz), bırakma, sonra W tuşu basılı tutup bırakma.
        /// Karo: eldeki dört renkli karo üç kez döndürülür.
        /// </summary>
        /// <summary>Yalnızca yıldız süzülmesi videoları (Ege, 2026-11-26: "arka plan uzayı hafif hareket etsin").</summary>
        public static bool StarsOnly;

        /// <summary>Komut satırı: sahneyi kurar, yalnızca yıldız süzülmesi seçeneklerinin karelerini çeker.</summary>
        public static void RunStarsAfterSetup()
        {
            StarsOnly = true;
            RunMotionAfterSetup();
        }

        // Her seçenek gerçek hızında 8 saniye: kamera durur, yalnızca yıldızlar oynar. Menüdeki gibi bütün gezegen görünür.
        private static void CaptureStars(Camera camera, Game.Play.PlacementController play)
        {
            const float fps = 12.5f;
            CellMap map = Game.Play.PlacementController.BuildDemoMap(Core.Play.GameConfig.Default.WithPlanet(2, 120), 7, 70);
            play.MapView.Rebuild(map);
            camera.transform.rotation = Game.Play.CameraMath.OrbitRotation(20f, 18f);
            camera.transform.position = -camera.transform.forward * 40f;
            float size = Game.Play.CameraMath.PlanetFrameSize(play.MapView.PlanetRadius, 16f / 9f) * 1.25f;
            var all = Object.FindObjectsByType<Game.Play.StarfieldView>(FindObjectsSortMode.None);
            for (int style = 1; style <= 4; style++)
            {
                int frame = 0;
                for (float time = 0f; time < 8f; time += 1f / fps, frame++)
                {
                    foreach (Game.Play.StarfieldView stars in all)
                    {
                        stars.ApplyDrift(style, time);
                    }
                    Capture(camera, size, "yildiz/yildiz-" + (style - 1) + "/" + frame.ToString("000"), false);
                }
            }
            foreach (Game.Play.StarfieldView stars in all)
            {
                stars.ApplyDrift(0, 0f);
            }
        }

        private static void CaptureMotion(Camera camera, Game.Play.PlacementController play)
        {
            if (StarsOnly)
            {
                CaptureStars(camera, play);
                return;
            }
            const float fps = 25f;
            const float dt = 1f / fps;
            // Dolu, renkli bir gezegen: dönerken hareket okunsun.
            CellMap map = Game.Play.PlacementController.BuildDemoMap(Core.Play.GameConfig.Default.WithPlanet(2, 120), 7, 70);
            play.MapView.Rebuild(map);
            for (int style = 0; style < 4; style++)
            {
                var motion = new Game.Play.OrbitMotion(20f, 10f);
                var rng = new System.Random(3);
                int frame = 0;
                for (float time = 0f; time < 3.2f; time += dt, frame++)
                {
                    Vector2 keys = Vector2.zero;
                    if (time >= 0.3f && time < 1.0f)
                    {
                        // Sürükleme: saniyede ~110 derece sağa, hafif yukarı; kareden kareye düzensiz (insan eli).
                        float jitter = 0.65f + 0.7f * (float)rng.NextDouble();
                        motion.Drag(new Vector2(-110f * dt * jitter, 18f * dt * (0.5f + (float)rng.NextDouble())), dt);
                    }
                    if (time >= 1.8f && time < 2.5f)
                    {
                        keys = new Vector2(0f, -70f); // W: gezegen yukarı doğru çevrilir
                    }
                    motion.Step(style, keys, dt, Game.Play.CameraController.MaxPitch);
                    camera.transform.rotation = Game.Play.CameraMath.OrbitRotation(motion.Yaw, motion.Pitch);
                    camera.transform.position = -camera.transform.forward * 40f;
                    Capture(camera, MainSceneSetup.CameraOrthographicSize, "hareket/gezegen-" + style + "/" + frame.ToString("000"), false);
                }
            }

            // Karo döndürme: oyunun kendi oturumunda, ilk sınır hücresinin üstünde dört renkli karo.
            Core.Play.PlacementSession session = play.Session;
            play.MapView.Rebuild(session.Map);
            session.ReplaceHand(new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Neutral));
            play.RefreshScene();
            CellCoord cell = session.Map.GetFrontierSorted()[0];
            play.HoverAt(play.MapView.Layout.CellToWorld(cell));
            Face(camera, play.MapView, cell);
            MeshFilter handFilter = play.HandObject.GetComponent<MeshFilter>();
            Vector3 handScale = play.HandObject.transform.localScale;
            float[] presses = { 0.3f, 0.95f, 1.6f };
            for (int style = 0; style < 4; style++)
            {
                session.ReplaceHand(new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Neutral));
                int frame = 0;
                int done = 0;
                float lastPress = -10f;
                Mesh slide = null;
                for (float time = 0f; time < 2.4f; time += dt, frame++)
                {
                    if (done < presses.Length && time >= presses[done])
                    {
                        session.RotateHandClockwise();
                        lastPress = presses[done];
                        done++;
                    }
                    float since = time - lastPress;
                    float seconds = Game.Play.MotionFeel.SlideSeconds(style);
                    Object.DestroyImmediate(slide);
                    if (seconds > 0f && since < seconds)
                    {
                        float eased = Game.Play.MotionFeel.SlideEase(style, since / seconds);
                        slide = TileMeshBuilder.BuildSlidingMesh(session.Hand, play.MapView.Palette, play.MapView.ShapeOf(cell), 1, eased);
                        handFilter.sharedMesh = slide;
                    }
                    else
                    {
                        slide = null;
                        handFilter.sharedMesh = play.MapView.GetTileMesh(session.Hand, cell);
                    }
                    float breath = style == 3 ? Game.Play.MotionFeel.BreathScale(since) : 1f;
                    play.HandObject.transform.localScale = handScale * breath;
                    Capture(camera, Game.Play.CameraController.DefaultMinSize * 0.75f, "hareket/karo-" + style + "/" + frame.ToString("000"), false);
                }
                Object.DestroyImmediate(slide);
                play.HandObject.transform.localScale = handScale;
            }
        }

        internal static void Face(Camera camera, MapView view, CellCoord cell)
        {
            Vector2 angles = Game.Play.CameraMath.FacePoint(view.transform.TransformDirection(view.CellNormal(cell)));
            camera.transform.rotation = Game.Play.CameraMath.OrbitRotation(angles.x, angles.y);
            camera.transform.position = -camera.transform.forward * 40f;
        }

        // Oyun kamerası ve arayüz kamerası aynı dokuya: haritanın üstünde arayüz (görev etiketleri) birlikte görünür.
        // Etiketler oyun kamerasının dokudaki yerine göre konduğu için önce doku bağlanır, sonra etiketler hesaplanır.
        internal static void CaptureComposite(Camera camera, Camera uiCamera, float orthographicSize, Game.Play.HudView hud,
            string name)
        {
            camera.orthographicSize = orthographicSize;
            uiCamera.orthographicSize = PixelDisplay.DefaultHeight * 0.5f / hud.AppliedUiScale; // büyük arayüz (2026-12-08)
            var target = new RenderTexture(PixelDisplay.DefaultWidth * RenderScale, PixelDisplay.DefaultHeight * RenderScale, 24, RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Bilinear,
                antiAliasing = PixelDisplay.Msaa,
            };
            target.Create();
            camera.targetTexture = target;
            hud.UpdateQuestTags(false, default);
            if (hud.QuestTagsShown.Count > 0)
            {
                // İlk haritadaki görevin etiketinin üzerine gel: açık kenarları vurgulanır.
                foreach (Game.Play.QuestTag tag in hud.QuestTagsShown)
                {
                    if (tag.QuestId != Game.Play.QuestTags.HandTag)
                    {
                        hud.UpdateQuestTags(true, Vector2Int.RoundToInt(tag.Rect.center));
                        break;
                    }
                }
            }
            camera.Render();
            camera.targetTexture = null;
            Texture2D map = Read(target);

            // URP'de ikinci temel kamera zemini siler: arayüz saydam zeminle ayrı çizilir, sonra üst üste konur.
            Color background = uiCamera.backgroundColor;
            uiCamera.backgroundColor = Color.clear;
            uiCamera.targetTexture = target;
            uiCamera.Render();
            uiCamera.targetTexture = null;
            uiCamera.backgroundColor = background;
            Texture2D ui = Read(target);

            Color32[] mapPixels = map.GetPixels32();
            Color32[] uiPixels = ui.GetPixels32();
            for (int i = 0; i < mapPixels.Length; i++)
            {
                if (uiPixels[i].a > 127)
                {
                    mapPixels[i] = uiPixels[i];
                }
            }
            map.SetPixels32(mapPixels);
            map.Apply();
            Write(map, name);
            Object.DestroyImmediate(map);
            Object.DestroyImmediate(ui);
            target.Release();
            Object.DestroyImmediate(target);
        }

        private static void CaptureFlat(Camera camera, string name)
        {
            Capture(camera, PixelDisplay.DefaultHeight * 0.5f, name, snap: false);
        }

        internal static void Capture(Camera camera, float orthographicSize, string name, bool snap = true, int width = 0)
        {
            camera.orthographicSize = orthographicSize;
            var target = new RenderTexture((width > 0 ? width : PixelDisplay.DefaultWidth) * RenderScale, PixelDisplay.DefaultHeight * RenderScale, 24,
                RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Bilinear,
                antiAliasing = PixelDisplay.Msaa,
            };
            target.Create();

            Vector3 original = camera.transform.position;
            if (snap)
            {
                camera.transform.position = PixelMath.SnapToTexel(original, camera.transform.rotation,
                    PixelMath.TexelWorldSize(orthographicSize, target.height));
            }
            camera.targetTexture = target;
            camera.Render();
            camera.targetTexture = null;
            camera.transform.position = original;
            Save(target, name);
        }

        private static void Save(RenderTexture target, string name)
        {
            Texture2D small = Read(target);
            Write(small, name);
            Object.DestroyImmediate(small);
            target.Release();
            Object.DestroyImmediate(target);
        }

        private static Texture2D Read(RenderTexture target)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var small = new Texture2D(target.width, target.height, TextureFormat.RGBA32, false);
            small.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            small.Apply();
            RenderTexture.active = previous;
            return small;
        }

        private static void Write(Texture2D small, string name)
        {
            var big = new Texture2D(small.width * Upscale, small.height * Upscale, TextureFormat.RGB24, false);
            Color32[] source = small.GetPixels32();
            var pixels = new Color32[big.width * big.height];
            for (int y = 0; y < big.height; y++)
            {
                for (int x = 0; x < big.width; x++)
                {
                    pixels[y * big.width + x] = source[(y / Upscale) * small.width + x / Upscale];
                }
            }
            big.SetPixels32(pixels);
            big.Apply();
            string path = Path.Combine(OutputFolder, name + ".png");
            Directory.CreateDirectory(Path.GetDirectoryName(path)); // alt klasörlü adlar (hareket videoları)
            File.WriteAllBytes(path, big.EncodeToPNG());
            Object.DestroyImmediate(big);
        }
    }
}
