public class Solution
{
    public bool hasDuplicate(int[] nums)
    {
        HashSet<int> ele = [];

        for (int i = 0; i < nums.Length; i++)
        {
            if (!ele.Add(nums[i]))
                return true;
        }

        return false;
    }
}