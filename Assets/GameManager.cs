using System.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private GameData gameDataAsset;   // ScriptableObject
    public GameData Data => gameDataAsset;

    // UI tarafı bunun bitmesini bekliyor
    public Task LoadTask { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Inspector'dan GameData asset'i atamadıysan en azından runtime'da bir tane oluştur
        if (gameDataAsset == null)
        {
            Debug.LogWarning("GameManager: GameData asset atanmadı, runtime'da CreateInstance ile oluşturuyorum. " +
                             "Kalıcı asset için Project penceresinde GameData asset oluşturup buraya sürükle.");
            gameDataAsset = ScriptableObject.CreateInstance<GameData>();
        }

        LoadTask = InitializeAndLoadAsync();
    }

    private async Task InitializeAndLoadAsync()
    {
        // UgsBootstrap servisi başlatıyorsa, onu bekle
        if (UgsBootstrap.InitializationTask != null)
        {
            await UgsBootstrap.InitializationTask;
        }
        else
        {
            Debug.LogWarning("GameManager: UgsBootstrap.InitializationTask null. " +
                             "Sahnede UgsBootstrap script'li bir GameObject olduğundan ve Script Execution Order'da " +
                             "GameManager'dan önce çalıştığından emin ol.");
        }

        if (gameDataAsset == null)
        {
            Debug.LogError("GameManager: gameDataAsset hâlâ null, Cloud load iptal edildi.");
            return;
        }

        // 1) Cloud'dan yükle
        bool loadedFromCloud = await CloudSaveBridge.LoadGameFromCloudAsync(gameDataAsset);

        // 2) Cloud'da kayıt yoksa yeni oyuncu başlat
        if (!loadedFromCloud)
        {
            InitializeNewPlayer(gameDataAsset);
            await CloudSaveBridge.SaveGameToCloudAsync(gameDataAsset);
        }
    }

    private void InitializeNewPlayer(GameData data)
    {
        if (data == null)
        {
            Debug.LogError("InitializeNewPlayer: data null, initialize iptal.");
            return;
        }

        data.gold = 0;
        // diğer default değerlerin varsa burada ver
    }

    public Task SaveAsync()
    {
        return CloudSaveBridge.SaveGameToCloudAsync(gameDataAsset);
    }

    public Task ReloadFromCloudAsync()
    {
        return CloudSaveBridge.LoadGameFromCloudAsync(gameDataAsset);
    }
}
