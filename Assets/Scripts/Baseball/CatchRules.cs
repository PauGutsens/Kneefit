namespace KneeFit.Baseball
{
    public static class CatchRules
    {
        public static bool CanCatch(bool ballInFlight, bool alreadyRejected, bool onTiptoe) =>
            ballInFlight && !alreadyRejected && onTiptoe;
    }
}
