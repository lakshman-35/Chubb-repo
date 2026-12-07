
class searchAlgo
{
    public static int search(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == target)
            {
                return i; 
            }
        }
        return -1;
    }
}