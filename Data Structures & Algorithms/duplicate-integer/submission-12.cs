
public class Solution
{
    public bool hasDuplicate(int[] nums)
    {
        HashSet<int> numbers = new(nums.Length);

        foreach (var number in nums)
            if (!numbers.Add(number))
                return true;
        return false;
    }
}