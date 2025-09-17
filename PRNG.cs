namespace PacmanPRNG {
    public class PRNG {
        private int x;
        private const int a = 37;
        private const int m = 97;

        public PRNG(int seed) {
            x = seed;
        }

        public int Next() {
            x = (a * x) % m;
            return x;
        }
    }
}
