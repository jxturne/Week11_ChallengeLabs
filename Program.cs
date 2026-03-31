namespace Week11_ChallengeLabs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sort Test");
            int[] nums = { 2, 0, 2, 1, 1, 0 };
            sortNum(nums);
            Console.WriteLine(string.Join(", ", nums));
            Console.WriteLine("\nBallon Test");
            string test= "nlaebolko";
            Console.WriteLine(Ballons(test));
            string test2 = "loonbalxballpoon";
            Console.WriteLine(Ballons(test2));
        }
        //sort in place based on color, 0=red,1=white,2=blue
        public static void sortNum(int []nums)
        {
            for(int i =0; i<nums.Length; i++)
            {
                for(int j= i+1; j<nums.Length;j++)
                {
                    if (nums[i] > nums[j])
                    {
                        int tempvar = nums[i];
                        nums[i] = nums[j];
                        nums[j] = tempvar;
                    }
                }
            }
        }
        //Given a a string,form the word "ballon as many times a s possible return max number
        public static int Ballons(string b)
        {
            int count = 0;

            Dictionary<char,int>charcount = new Dictionary<char, int>();

            if (b.Length < 7)
                return 0;

            foreach (char c in b)
            {
                if (charcount.ContainsKey(c))
                {
                    charcount[c]++;

                }
                else
                    charcount[c] = 1;
            }


            while(charcount.ContainsKey('b')&&charcount['b'] >=1
                && charcount.ContainsKey('a')&& charcount['a']>=1
                && charcount.ContainsKey('l')&& charcount['l']>=2
                && charcount.ContainsKey('o')&& charcount['o']>=2
                && charcount.ContainsKey('n') && charcount['n'] >= 1)
            
            
            {
                count++;
                charcount['b']--;
                charcount['a']--;
                charcount['l']-=2;
                charcount['o']-=2;
                charcount['n']--;
            }
            return count;
        }
    }
}
