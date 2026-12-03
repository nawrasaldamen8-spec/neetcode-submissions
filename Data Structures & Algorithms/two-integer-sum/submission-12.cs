public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int, int> seen = new(nums.Length);


        for (int i = 0; i < nums.Length; i++)
        {
            int complete = target - nums[i];
            if (seen.TryGetValue(complete, out int index))
                return [index, i];

            seen[nums[i]] = i;
        }

        return [];
    }
}