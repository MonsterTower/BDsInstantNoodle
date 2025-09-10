using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace BDsInstantNoodle
{
    public class CompEatenGraphic : ThingComp
    {
        public CompProperties_EatenGraphic Props => this.props as CompProperties_EatenGraphic;
        public Graphic Graphic => graphic ?? (graphic = Props.graphicData.Graphic);
        private Graphic graphic;
    }
}
