using System;
using System.Collections.Generic;
using System.Linq;
using SQCrop2ML_SticsPriestleyTaylor.DomainClass;
using SQCrop2ML_SticsPriestleyTaylor.Strategies;

namespace SiriusModel.Model.SticsPriestleyTaylor
{
    class SticsPriestleyTaylorWrapper :  UniverseLink
    {
        private SticsPriestleyTaylorState s;
        private SticsPriestleyTaylorState s1;
        private SticsPriestleyTaylorRate r;
        private SticsPriestleyTaylorAuxiliary a;
        private SticsPriestleyTaylorExogenous ex;
        private SticsPriestleyTaylorComponent sticspriestleytaylorComponent;

        public SticsPriestleyTaylorWrapper(Universe universe) : base(universe)
        {
            s = new SticsPriestleyTaylorState();
            r = new SticsPriestleyTaylorRate();
            a = new SticsPriestleyTaylorAuxiliary();
            ex = new SticsPriestleyTaylorExogenous();
            sticspriestleytaylorComponent = new SticsPriestleyTaylor();
            loadParameters();
        }

        public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     
        public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     
        public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     
        public double netRadiationEquivalentEvaporation{ get { return a.netRadiationEquivalentEvaporation;}} 
     
        public double equilibriumEvaporation{ get { return a.equilibriumEvaporation;}} 
     

        public SticsPriestleyTaylorWrapper(Universe universe, SticsPriestleyTaylorWrapper toCopy, bool copyAll) : base(universe)
        {
            s = (toCopy.s != null) ? new SticsPriestleyTaylorState(toCopy.s, copyAll) : null;
            r = (toCopy.r != null) ? new SticsPriestleyTaylorRate(toCopy.r, copyAll) : null;
            a = (toCopy.a != null) ? new SticsPriestleyTaylorAuxiliary(toCopy.a, copyAll) : null;
            ex = (toCopy.ex != null) ? new SticsPriestleyTaylorExogenous(toCopy.ex, copyAll) : null;
            if (copyAll)
            {
                sticspriestleytaylorComponent = (toCopy.sticspriestleytaylorComponent != null) ? new SticsPriestleyTaylor(toCopy.sticspriestleytaylorComponent) : null;
            }
        }

        public void Init(){
            setExogenous();
            loadParameters();
            sticspriestleytaylorComponent.Init(s, s1, r, a, ex);
        }

        private void loadParameters()
        {
            sticspriestleytaylorComponent.atmosphericPressure = 1000.0; 
            sticspriestleytaylorComponent.albedo = 0.20; 
            sticspriestleytaylorComponent.latentHeat = 2.5; 
            sticspriestleytaylorComponent.transmissionCoefficient = 0.72; 
            sticspriestleytaylorComponent.netLongwaveConstant = 0.9504; 
            sticspriestleytaylorComponent.alphaPT = 1.26; 
        }

        public void EstimateSticsPriestleyTaylor(double meanTemperature, double globalRadiation)
        {
            ex.meanTemperature = meanTemperature;
            ex.globalRadiation = globalRadiation;
            sticspriestleytaylorComponent.CalculateModel(s,s1, r, a, ex);
        }

    }

}