using Fusion;
using System.Threading.Tasks;
using UnityEngine;

public class Launcher : MonoBehaviour
{
    private static Launcher _instance;

    [SerializeField] private NetworkRunner m_NetworkRunnerPrefab;

    private void Awake()
    {
        if(_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public async void StartHost() 
    {
        await StartGame(GameMode.Host);
    }

    public async void StartClient()
    {
        await StartGame(GameMode.Client);
    }

    private async Task StartGame(GameMode gameMode) 
    {
        NetworkRunner runner = Instantiate(m_NetworkRunnerPrefab);


        InputProvider inputProvider = runner.GetComponent<InputProvider>();

        runner.AddCallbacks(inputProvider);

        await runner.StartGame(new StartGameArgs
        {
            GameMode = gameMode,
            SessionName = "TestRoom",
            Scene = SceneRef.FromIndex(1),
            SceneManager = runner.GetComponent<NetworkSceneManagerDefault>()
        });
    }
}
