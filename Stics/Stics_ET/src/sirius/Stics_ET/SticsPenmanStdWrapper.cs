using System;
using System.Collections.Generic;
using System.Linq;
using SQCrop2ML_SticsPenmanStd.DomainClass;
using SQCrop2ML_SticsPenmanStd.Strategies;

namespace SiriusModel.Model.SticsPenmanStd
{
    class SticsPenmanStdWrapper :  UniverseLink
    {
        private SticsPenmanStdState s;
        private SticsPenmanStdState s1;
        private SticsPenmanStdRate r;
        private SticsPenmanStdAuxiliary a;
        private SticsPenmanStdExogenous ex;
        private SticsPenmanStdComponent sticspenmanstdComponent;

        public SticsPenmanStdWrapper(Universe universe) : base(universe)
        {
            s = new SticsPenmanStdState();
            r = new SticsPenmanStdRate();
            a = new SticsPenmanStdAuxiliary();
            ex = new SticsPenmanStdExogenous();
            sticspenmanstdComponent = new SticsPenmanStd();
            loadParameters();
        }

        public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     
        public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     

        public SticsPenmanStdWrapper(Universe universe, SticsPenmanStdWrapper toCopy, bool copyAll) : base(universe)
        {
            s = (toCopy.s != null) ? new SticsPenmanStdState(toCopy.s, copyAll) : null;
            r = (toCopy.r != null) ? new SticsPenmanStdRate(toCopy.r, copyAll) : null;
            a = (toCopy.a != null) ? new SticsPenmanStdAuxiliary(toCopy.a, copyAll) : null;
            ex = (toCopy.ex != null) ? new SticsPenmanStdExogenous(toCopy.ex, copyAll) : null;
            if (copyAll)
            {
                sticspenmanstdComponent = (toCopy.sticspenmanstdComponent != null) ? new SticsPenmanStd(toCopy.sticspenmanstdComponent) : null;
            }
        }

        public void Init(){
            setExogenous();
            loadParameters();
            sticspenmanstdComponent.Init(s, s1, r, a, ex);
        }

        private void loadParameters()
        {
            sticspenmanstdComponent.latentHeat = 2.45; 
        }

        public void EstimateSticsPenmanStd(double netRadiation, double slopeVapourPressure, double saturationDeficit, double windSpeed)
        {
            a.netRadiation = netRadiation;
            a.slopeVapourPressure = slopeVapourPressure;
            a.saturationDeficit = saturationDeficit;
            ex.windSpeed = windSpeed;
            sticspenmanstdComponent.CalculateModel(s,s1, r, a, ex);
        }

    }

}