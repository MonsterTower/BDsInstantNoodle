using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace BDsInstantNoodle
{
    public class CompProperties_EatenGraphic : CompProperties
    {
        public CompProperties_EatenGraphic()
        {
            compClass = typeof(CompEatenGraphic);
        }
        public GraphicData graphicData;
    }
}
