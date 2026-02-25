// See https://aka.ms/new-console-template for more information


//1
// o(n) time, o(1) space
static int getMax(int[] arr)
{
    int current = 0;
    int max = int.MinValue;
    for (int i = 0; i < arr.Length; i++)
    {
        current = Math.Max(current + arr[i], arr[i]);
        Console.WriteLine(current - arr[i]);
        max = Math.Max(max, current);
    }
    return max;
}

//2 - למטה 


//3
// o(n^2) time, o(n) space
static List<int> minRemove(int[] arr)
{
    int n = arr.Length;
    if (n == 0) return new List<int>();

    int[] dp = new int[n];
    int[] parent = new int[n];
    int maxLength = 0;
    int lastIndex = -1;

    for (int i = 0; i < n; i++)
    {
        dp[i] = 1;
        parent[i] = -1;
        for (int j = 0; j < i; j++)
        {
            if (arr[i] >= arr[j] && dp[j] + 1 > dp[i])
            {
                dp[i] = dp[j] + 1;
                parent[i] = j;
            }
        }
        if (dp[i] > maxLength)
        {
            maxLength = dp[i];
            lastIndex = i;
        }
    }
    return getArr(arr, parent, lastIndex);
}
static List<int> getArr(int[] nums, int[] parent, int lastIndex)
{
    // o(n) time, o(n) space
    List<int> result = new List<int>();
    while (lastIndex != -1)
    {
        result.Add(nums[lastIndex]);
        lastIndex = parent[lastIndex];
    }
    result.Reverse();
    return result;
}


//4
// o(n) time, o(n) space
static int CountSubarrays(int[] nums, int X)
{
    Dictionary<int, int> counts = new Dictionary<int, int>();
    counts[0] = 1;

    int currentSum = 0;
    int found = 0;

    foreach (int num in nums)
    {
        currentSum += num;
        int target = currentSum - X;
        if (counts.ContainsKey(target))
        {
            found += counts[target];
        }
        if (counts.ContainsKey(currentSum))
            counts[currentSum]++;
        else
            counts[currentSum] = 1;
    }
    return found;
}


//5
// o(1) time, o(1) space
static int minEggs(int n, int t, int s)
{
    int both = (t + s) - n;
    int Toys = t - both;
    int Stickers = s - both;
    return Math.Max(Toys, Stickers) + 1;
}

//2
//o(1) time, o(n) space
public class SetWithTimer
{
    private Dictionary<int, (int value, int timestamp)> data = new Dictionary<int, (int, int)>();
    private int allVal = 0;
    private int allTimer = -1;
    private int timer = 0;

    public void Set(int key, int val)
    {
        timer++;
        data[key] = (val, timer);
    }

    public int Get(int key)
    {
        if (!data.ContainsKey(key)) return allTimer != -1 ? allVal : 0;
        var (val, ts) = data[key];
        return ts < allTimer ? allVal : val;
    }

    public void SetAll(int val)
    {
        timer++;
        allVal = val;
        allTimer = timer;
    }
}