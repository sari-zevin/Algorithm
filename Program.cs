#region ex1
/*int[] ex1(int[] arr)
{
    int currentSum = arr[0];
    int globalSum = arr[0];

    int start = 0;
    int end = 0;
    int tempStart = 0;

    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] > currentSum + arr[i])
        {
            currentSum = arr[i];
            tempStart = i;
        }
        else
        {
            currentSum += arr[i];
        }

        if (currentSum > globalSum)
        {
            globalSum = currentSum;
            start = tempStart;
            end = i;
        }
    }

    int[] result = new int[end - start + 1];
    for (int i = start; i <= end; i++)
    {
        result[i - start] = arr[i];
    }

    return result;
}*/
#endregion

#region ex2
/*using System;
using System.Collections.Generic;

public class SetAllMap<TKey, TValue>
{
    private Dictionary<TKey, (TValue value, int timestamp)> map;

    private TValue globalValue;
    private int globalTimestamp;

    private int currentTimestamp;

    public SetAllMap()
    {
        map = new Dictionary<TKey, (TValue, int)>();
        globalTimestamp = -1;
        currentTimestamp = 0;
    }
    public void Set(TKey key, TValue val)
    {
        currentTimestamp++;
        map[key] = (val, currentTimestamp);
    }
    public TValue Get(TKey key)
    {
        if (!map.ContainsKey(key))
            throw new KeyNotFoundException("Key not found");

        var (value, ts) = map[key];

        if (ts >= globalTimestamp)
            return value;
        else
            return globalValue;
    }
    public void SetAll(TValue val)
    {
        currentTimestamp++;
        globalValue = val;
        globalTimestamp = currentTimestamp;
    }
}*/
#endregion

#region ex3
/*List<int> LongestNonDecreasingSubsequence(int[] nums)
{
    int n = nums.Length;

    int[] tails = new int[n];        
    int[] tailsIndex = new int[n];   
    int[] prev = new int[n];     

    int length = 0;

    for (int i = 0; i < n; i++)
    {
        int left = 0, right = length;

        while (left < right)
        {
            int mid = (left + right) / 2;
            if (tails[mid] <= nums[i])
                left = mid + 1;
            else
                right = mid;
        }

        int pos = left;

        tails[pos] = nums[i];
        tailsIndex[pos] = i;

        prev[i] = pos > 0 ? tailsIndex[pos - 1] : -1;

        if (pos == length)
            length++;
    }

    List<int> result = new List<int>();
    int index = tailsIndex[length - 1];

    while (index >= 0)
    {
        result.Add(nums[index]);
        index = prev[index];
    }

    result.Reverse();
    return result;
}*/
#endregion

#region ex4  התייחסתי לזה שאין ערכים שליליים
/*int CountSubarraysWithSumNaive(int[] arr, int X)
{
    int left = 0;
    int currentSum = 0;
    int count = 0;

    for (int right = 0; right < arr.Length; right++)
    {
        currentSum += arr[right];

        while (currentSum > X && left <= right)
        {
            currentSum -= arr[left];
            left++;
        }

        if (currentSum == X)
        {
            count++;
        }
    }
    return count;
}

int CountSubarraysWithSum(int[] arr, int X)
{
    return CountAtMost(arr, X) - CountAtMost(arr, X - 1);
}

int CountAtMost(int[] arr, int K)
{
    if (K < 0) return 0;

    int left = 0;
    int sum = 0;
    int count = 0;

    for (int right = 0; right < arr.Length; right++)
    {
        sum += arr[right];

        while (sum > K)
        {
            sum -= arr[left];
            left++;
        }

        count += right - left + 1;
    }

    return count;
}*/

//4 אם זה כולל שליליים
/*int CntSumSubarrays(int[] nums, int target)
{
    Dictionary<int, int> sum = new Dictionary<int, int>();
    sum[0] = 1;
    int currentSum = 0;
    int count = 0;
    for (int i = 0; i < nums.Length; i++)
    {
        currentSum += nums[i];
        if (sum.ContainsKey(currentSum - target))
            count += sum[currentSum - target];
        if (!sum.ContainsKey(currentSum))
        {
            sum[currentSum] = 0;
        }
        sum[currentSum]++;
    }
    return count;
}*/
#endregion

#region ex5
/*int minNumToTake(int n, int s, int t)
{
    return Math.Max(n - s, n - t) + 1;
}*/
#endregion