using System;
using System.Collections.Generic;
using System.Linq;
using SQCrop2ML_SticsPenmanOriginal.DomainClass;
using SQCrop2ML_SticsPenmanOriginal.Strategies;

namespace SiriusModel.Model.SticsPenmanOriginal
{
    class SticsPenmanOriginalWrapper :  UniverseLink
    {
        private SticsPenmanOriginalState s;
        private SticsPenmanOriginalState s1;
        private SticsPenmanOriginalRate r;
        private SticsPenmanOriginalAuxiliary a;
        private SticsPenmanOriginalExogenous ex;
        private SticsPenmanOriginalComponent sticspenmanoriginalComponent;

        public SticsPenmanOriginalWrapper(Universe universe) : base(universe)
        {
            s = new SticsPenmanOriginalState();
            r = new SticsPenmanOriginalRate();
            a = new SticsPenmanOriginalAuxiliary();
            ex = new SticsPenmanOriginalExogenous();
            sticspenmanoriginalComponent = new SticsPenmanOriginal();
            loadParameters();
        }

        public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     
        public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     
        public double latentHeat{ get { return a.latentHeat;}} 
     
        public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     
        public double saturationDeficit{ get { return a.saturationDeficit;}} 
     
        public double saturationVapourPressure{ get { return a.saturationVapourPressure;}} 
     
        public double extraterrestrialRadiation{ get { return a.extraterrestrialRadiation;}} 
     
        public double solarDeclination{ get { return a.solarDeclination;}} 
     
        public double insolationFraction{ get { return a.insolationFraction;}} 
     
        public double netLongwaveRadiation{ get { return a.netLongwaveRadiation;}} 
     
        public double netRadiation{ get { return a.netRadiation;}} 
     

        public SticsPenmanOriginalWrapper(Universe universe, SticsPenmanOriginalWrapper toCopy, bool copyAll) : base(universe)
        {
            s = (toCopy.s != null) ? new SticsPenmanOriginalState(toCopy.s, copyAll) : null;
            r = (toCopy.r != null) ? new SticsPenmanOriginalRate(toCopy.r, copyAll) : null;
            a = (toCopy.a != null) ? new SticsPenmanOriginalAuxiliary(toCopy.a, copyAll) : null;
            ex = (toCopy.ex != null) ? new SticsPenmanOriginalExogenous(toCopy.ex, copyAll) : null;
            if (copyAll)
            {
                sticspenmanoriginalComponent = (toCopy.sticspenmanoriginalComponent != null) ? new SticsPenmanOriginal(toCopy.sticspenmanoriginalComponent) : null;
            }
        }

        public void Init(){
            setExogenous();
            loadParameters();
            sticspenmanoriginalComponent.Init(s, s1, r, a, ex);
        }

        private void loadParameters()
        {
            sticspenmanoriginalComponent.atmosphericPressure = 1000.0; 
            sticspenmanoriginalComponent.prescribeLatentHeat = false; 
            sticspenmanoriginalComponent.latentHeatPrescribed = 2.45; 
            sticspenmanoriginalComponent.latitude = 29.652; 
            sticspenmanoriginalComponent.angstromA = 0.18; 
            sticspenmanoriginalComponent.angstromB = 0.62; 
            sticspenmanoriginalComponent.albedo = 0.2; 
        }

        public void EstimateSticsPenmanOriginal(double meanTemperature, double vapourPressure, int dayOfYear, double globalRadiation, double windSpeed)
        {
            ex.meanTemperature = meanTemperature;
            ex.vapourPressure = vapourPressure;
            ex.dayOfYear = dayOfYear;
            ex.globalRadiation = globalRadiation;
            ex.windSpeed = windSpeed;
            sticspenmanoriginalComponent.CalculateModel(s,s1, r, a, ex);
        }

    }

}