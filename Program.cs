using System;

public class Program
{
    public static int[] TwoSum(int[] nums, int target)
    {
        int difference = 0;
        Dictionary<int,int>dic = new Dictionary<int,int>();
        for (int i = 0; i < nums.Length; i++)
        {
              dic[nums[i]] = i;

        }
        for (int i = 0; i < nums.Length; i++)
        {
            difference = target - nums[i];
            if (dic.ContainsKey(difference) && dic[difference] != i)
            {
                return new int[] { i, dic[difference] };
            }
        }
        return new int[0];
    }

}