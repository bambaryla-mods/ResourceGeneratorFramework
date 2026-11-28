using Verse;

namespace BambaResourceGenerator
{
    [StaticConstructorOnStartup]
    public static class StartPatch
    {
        static StartPatch()
        {
            StaticCollectionCached.InitList();
        }
    }
}