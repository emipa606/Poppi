using Verse;

namespace Poppi;

public class CompProperties_Lumbering : CompProperties
{
    public readonly GraphicData cycledGraphic = null;
    public readonly bool staggerEffect = true;
    public float secondsBetweenSteps;
    public float secondsPerStep;

    public CompProperties_Lumbering()
    {
        compClass = typeof(CompLumbering);
    }
}

public class CompLumbering : ThingComp
{
    private bool cycled;
    private int ticksToCycle = -1;

    private Pawn Lumberer => parent as Pawn;

    private CompProperties_Lumbering Props => (CompProperties_Lumbering)props;

    public override void CompTick()
    {
        if (Props.secondsBetweenSteps <= 0f)
        {
            Log.ErrorOnce("CompLumbering: secondsBetweenSteps must be greater than zero.", 132);
        }

        if (Props.secondsPerStep <= 0f)
        {
            Log.ErrorOnce("CompLumbering: secondsPerStep must be greater than zero.", 133);
        }

        if (Lumberer == null || Props.secondsPerStep <= 0f || Find.TickManager.TicksGame <= ticksToCycle ||
            !(Lumberer.pather?.MovingNow ?? false))
        {
            return;
        }

        cycled = !cycled;
        ticksToCycle = Find.TickManager.TicksGame + Props.secondsPerStep.SecondsToTicks();
        ResolveGraphicState();

        if (Props.staggerEffect)
        {
            Lumberer.stances.stagger.StaggerFor(Props.secondsBetweenSteps.SecondsToTicks());
        }
    }

    public override void PostExposeData()
    {
        base.PostExposeData();
        Scribe_Values.Look(ref cycled, nameof(cycled));
        Scribe_Values.Look(ref ticksToCycle, nameof(ticksToCycle), -1);
    }

    private void ResolveGraphicState()
    {
        if (Props.cycledGraphic != null && Lumberer.Drawer?.renderer?.renderTree is { } renderTree)
        {
            renderTree.SetDirty();
        }
    }
}