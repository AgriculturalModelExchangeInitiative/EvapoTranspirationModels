using System;
using System.Collections.Generic;
using System.Linq;
using SQCrop2ML_SticsPriestleyTaylorOriginal.DomainClass;
using SQCrop2ML_SticsPriestleyTaylorOriginal.Strategies;

namespace SiriusModel.Model.SticsPriestleyTaylorOriginal
{
    class SticsPriestleyTaylorOriginalWrapper :  UniverseLink
    {
        private SticsPriestleyTaylorOriginalState s;
        private SticsPriestleyTaylorOriginalState s1;
        private SticsPriestleyTaylorOriginalRate r;
        private SticsPriestleyTaylorOriginalAuxiliary a;
        private SticsPriestleyTaylorOriginalExogenous ex;
        private SticsPriestleyTaylorOriginalComponent sticspriestleytaylororiginalComponent;

        public SticsPriestleyTaylorOriginalWrapper(Universe universe) : base(universe)
        {
            s = new SticsPriestleyTaylorOriginalState();
            r = new SticsPriestleyTaylorOriginalRate();
            a = new SticsPriestleyTaylorOriginalAuxiliary();
            ex = new SticsPriestleyTaylorOriginalExogenous();
            sticspriestleytaylororiginalComponent = new SticsPriestleyTaylorOriginal();
            loadParameters();
        }

        public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     
        public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     
        public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     
        public double netRadiationEquivalentEvaporation{ get { return a.netRadiationEquivalentEvaporation;}} 
     
        public double equilibriumEvaporation{ get { return a.equilibriumEvaporation;}} 
     

        public SticsPriestleyTaylorOriginalWrapper(Universe universe, SticsPriestleyTaylorOriginalWrapper toCopy, bool copyAll) : base(universe)
        {
            s = (toCopy.s != null) ? new SticsPriestleyTaylorOriginalState(toCopy.s, copyAll) : null;
            r = (toCopy.r != null) ? new SticsPriestleyTaylorOriginalRate(toCopy.r, copyAll) : null;
            a = (toCopy.a != null) ? new SticsPriestleyTaylorOriginalAuxiliary(toCopy.a, copyAll) : null;
            ex = (toCopy.ex != null) ? new SticsPriestleyTaylorOriginalExogenous(toCopy.ex, copyAll) : null;
            if (copyAll)
            {
                sticspriestleytaylororiginalComponent = (toCopy.sticspriestleytaylororiginalComponent != null) ? new SticsPriestleyTaylorOriginal(toCopy.sticspriestleytaylororiginalComponent) : null;
            }
        }

        public void Init(){
            setExogenous();
            loadParameters();
            sticspriestleytaylororiginalComponent.Init(s, s1, r, a, ex);
        }

        private void loadParameters()
        {
            sticspriestleytaylororiginalComponent.atmosphericPressure = 1000.0; 
            sticspriestleytaylororiginalComponent.albedo = 0.20; 
            sticspriestleytaylororiginalComponent.latentHeat = 2.5; 
            sticspriestleytaylororiginalComponent.transmissionCoefficient = 0.72; 
            sticspriestleytaylororiginalComponent.netLongwaveConstant = 0.9504; 
            sticspriestleytaylororiginalComponent.alphaPT = 1.26; 
        }

        public void EstimateSticsPriestleyTaylorOriginal(double meanTemperature, double globalRadiation)
        {
            ex.meanTemperature = meanTemperature;
            ex.globalRadiation = globalRadiation;
            sticspriestleytaylororiginalComponent.CalculateModel(s,s1, r, a, ex);
        }

    }

}