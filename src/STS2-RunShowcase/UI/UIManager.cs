using UnityEngine;
using UnityEngine.UI;
using STS2_RunShowcase.Data;

namespace STS2_RunShowcase.UI
{
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        public static UIManager Instance => _instance;

        [Header("Main Canvas")]
        public Canvas MainCanvas;
        public CanvasScaler CanvasScaler;
        public GraphicRaycaster Raycaster;

        [Header("Panels")]
        public ShowcaseMenu ShowcaseMenu;
        public RunShowcaseGenerator ShowcaseGenerator;
        public MultiRunShowcaseMenu MultiRunShowcaseMenu;

        private bool _isMenuOpen;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            SetupCanvas();
        }

        private void SetupCanvas()
        {
            if (MainCanvas == null)
            {
                MainCanvas = gameObject.AddComponent<Canvas>();
                MainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                MainCanvas.sortingOrder = 100;
            }

            if (CanvasScaler == null)
            {
                CanvasScaler = gameObject.AddComponent<CanvasScaler>();
                CanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                CanvasScaler.referenceResolution = new Vector2(1920, 1080);
                CanvasScaler.matchWidthOrHeight = 0.5f;
            }

            if (Raycaster == null)
            {
                Raycaster = gameObject.AddComponent<GraphicRaycaster>();
            }
        }

        public void ToggleMenu()
        {
            _isMenuOpen = !_isMenuOpen;

            if (_isMenuOpen)
            {
                ShowMenu();
            }
            else
            {
                HideMenu();
            }
        }

        public void ShowMenu()
        {
            _isMenuOpen = true;

            if (ShowcaseMenu != null)
            {
                ShowcaseMenu.ShowMenu();
            }
        }

        public void HideMenu()
        {
            _isMenuOpen = false;

            if (ShowcaseMenu != null)
            {
                ShowcaseMenu.gameObject.SetActive(false);
            }
        }

        public void ShowRunDetail(Data.RunData runData)
        {
            if (ShowcaseGenerator != null)
            {
                ShowcaseGenerator.Initialize(runData);
                ShowcaseGenerator.gameObject.SetActive(true);
            }
        }

        public void HideRunDetail()
        {
            if (ShowcaseGenerator != null)
            {
                ShowcaseGenerator.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 显示多人战绩展示菜单
        /// </summary>
        public void ShowMultiRunShowcaseMenu()
        {
            _isMenuOpen = true;

            if (MultiRunShowcaseMenu != null)
            {
                MultiRunShowcaseMenu.ShowMenu();
            }
            else
            {
                // 如果多人菜单不存在，创建一个
                CreateMultiRunShowcaseMenu();
                if (MultiRunShowcaseMenu != null)
                {
                    MultiRunShowcaseMenu.ShowMenu();
                }
            }
        }

        /// <summary>
        /// 创建多人战绩展示菜单
        /// </summary>
        private void CreateMultiRunShowcaseMenu()
        {
            GameObject menuObj = new GameObject("MultiRunShowcaseMenu");
            menuObj.transform.SetParent(MainCanvas.transform, false);
            MultiRunShowcaseMenu = menuObj.AddComponent<MultiRunShowcaseMenu>();
        }

        /// <summary>
        /// 显示多人战绩详情
        /// </summary>
        public void ShowMultiRunDetail(MultiRunShowcase multiRunData)
        {
            if (ShowcaseGenerator != null)
            {
                ShowcaseGenerator.InitializeMultiRun(multiRunData);
                ShowcaseGenerator.gameObject.SetActive(true);
            }
        }

        private void Update()
        {
            // 检测快捷键打开菜单
            if (Input.GetKeyDown(KeyCode.F5))
            {
                ToggleMenu();
            }

            // ESC关闭菜单
            if (Input.GetKeyDown(KeyCode.Escape) && _isMenuOpen)
            {
                HideMenu();
            }
        }

        public static UIManager CreateUIManager()
        {
            GameObject uiManagerObj = new GameObject("RunShowcaseUIManager");
            UIManager uiManager = uiManagerObj.AddComponent<UIManager>();

            // 创建子对象
            GameObject canvasObj = new GameObject("ShowcaseCanvas");
            canvasObj.transform.SetParent(uiManagerObj.transform);

            uiManager.MainCanvas = canvasObj.AddComponent<Canvas>();
            uiManager.CanvasScaler = canvasObj.AddComponent<CanvasScaler>();
            uiManager.Raycaster = canvasObj.AddComponent<GraphicRaycaster>();

            // 创建菜单面板
            GameObject menuObj = new GameObject("ShowcaseMenu");
            menuObj.transform.SetParent(canvasObj.transform);
            uiManager.ShowcaseMenu = menuObj.AddComponent<ShowcaseMenu>();

            // 创建战绩展示生成器
            GameObject generatorObj = new GameObject("ShowcaseGenerator");
            generatorObj.transform.SetParent(canvasObj.transform);
            uiManager.ShowcaseGenerator = generatorObj.AddComponent<RunShowcaseGenerator>();

            return uiManager;
        }
    }
}
