public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> unique = new HashSet<int>();
        bool hasDuplicate = true;
        for (int i = 0; i < nums.Count(); i++){
            hasDuplicate = unique.Add(nums[i]);
            if (!hasDuplicate){
                return true;
            }
        }
        return false;
    }
}