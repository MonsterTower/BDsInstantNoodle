using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace BDsInstantNoodle
{
    public class InstantNoodle : ThingWithComps
    {
        public override Graphic Graphic
        {
            get
            {
                if (ParentHolder is Pawn_CarryTracker carryTracker && !carryTracker.pawn.pather.Moving && carryTracker.pawn.CurJobDef == JobDefOf.Ingest)
                {
                    return graphic ?? (graphic = GetComp<CompEatenGraphic>().Graphic);
                }
                return base.Graphic;
            }
        }
        private Graphic graphic;
    }
}
