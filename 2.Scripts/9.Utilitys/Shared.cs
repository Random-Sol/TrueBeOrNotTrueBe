
public static class Shared
{
    public static EnemyFactoryManager EnemyFactoryManager;
    public static IngameManager IngameManager;
    public static ResPoolManager ResPoolManager;
    public static UIManager UIManager;
    public static SoundManager SoundManager;
    public static TableDataBase TableDataBase;
    public static TableManager TableManager;
    public static PhotonMgr PhotonMgr;
    public static SceneManager SceneManager;
    public static Inventory Inventory;
    public static AvartarManager AvartartManager;
    //
    public static ActionCamaraObj ActionCamaraObj;
    public static MainCamera MainCamera;
    public static MinimapCamera MinimapCamera;
    public static LobbyUIManager LobbyUIManager;
    public static LoginManager LoginManager;
    public static SceneLoader SceneLoader;

	public static ActionCamaraObj SharedActionCamaraObj
    { get { return ActionCamaraObj; } }

    public static MainCamera SharedMainCamera
    { get { return MainCamera; } }
    //
    public static PhotonMgr SharedPhotonMgr
    { get { return PhotonMgr; } }

    public static ResPoolManager SharedResPoolManager  // ΩÃ±€≈Ê Unity Ver
    { get { return ResPoolManager; } }

    public static IngameManager SharedIngameManager
    { get { return IngameManager; } }

    public static UIManager SharedUIManager
    { get { return UIManager; } }

    public static EnemyFactoryManager SharedEnemyFactoryManager
    { get { return EnemyFactoryManager; } }

    public static SoundManager SharedSoundManager
    { get { return SoundManager; } }

    public static TableDataBase SharedTableDataBase
    { get { return TableDataBase; } }

    public static TableManager SharedTableManager
    { get { return TableManager; } }

    public static SceneManager SharedSceneManager
    { get { return SceneManager; } }

    public static Inventory SharedInventory
    { get { return Inventory; } }

    public static AvartarManager SharedAvartartManager
    { get { return AvartartManager; } }

    public static MinimapCamera SharedMinimapCamera
    { get { return MinimapCamera; } }

    public static LobbyUIManager SharedLobbyUIManager
    { get { return LobbyUIManager; } }

    public static LoginManager SharedLoginManager
    { get { return LoginManager; } }
	public static SceneLoader SharedSceneLoader
	{ get { return SceneLoader; } }
}
