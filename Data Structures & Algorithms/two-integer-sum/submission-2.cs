public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        int[] arr = new int[2];
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = 0; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    arr[0] = j;
                    arr[1] = i;
                    break;
                }
            }
        }
        return arr;
    }
}