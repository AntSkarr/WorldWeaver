namespace WorldWeaver.Data.MonoBehaviours;

public class WeaverDataTest : MonoBehaviour
{
	public bool IsFulfilled => Test != null && Test.IsFulfilled;
	public bool IsDefined => Test != null && Test.IsDefined;

	[SerializeField]
	private WeaverPlayerDataTest? Test;

	public string ModId;
	public PlayerDataTest.TestGroup[] testGroups;

	public void SetupTest(string ModId, PlayerDataTest.TestGroup[] testGroups)
	{
		Test = new(ModId)
		{
			TestGroups = testGroups	
		};
	}

	void Start()
	{
		if (!string.IsNullOrEmpty(ModId) && testGroups != null)
			SetupTest(ModId, testGroups);
	}
}
