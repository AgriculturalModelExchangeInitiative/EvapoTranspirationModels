
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using CRA.ModelLayer.MetadataTypes;
using CRA.ModelLayer.Core;
using CRA.ModelLayer.Strategy;
using System.Reflection;
using VarInfo=CRA.ModelLayer.Core.VarInfo;
using Preconditions=CRA.ModelLayer.Core.Preconditions;
using CRA.AgroManagement;       
using SticsPriestleyTaylorStd.DomainClass;
namespace SticsPriestleyTaylorStd.Strategies
{
    public class SaturationVapourPressureDeficit : IStrategySticsPriestleyTaylorStd
    {
        public SaturationVapourPressureDeficit()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd1.PropertyName = "meanTemperature";
            pd1.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd2.PropertyName = "vapourPressure";
            pd2.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.vapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.vapourPressure);
            _inputs0_0.Add(pd2);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd3.PropertyName = "saturationDeficit";
            pd3.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit);
            _outputs0_0.Add(pd3);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd4.PropertyName = "saturationVapourPressure";
            pd4.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationVapourPressure).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationVapourPressure);
            _outputs0_0.Add(pd4);
            mo0_0.Outputs=_outputs0_0;
            //Associated strategies
            List<string> lAssStrat0_0 = new List<string>();
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            //Adding the modeling options to the modeling options manager
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();

        }

        public string Description
        {
            get { return "Saturation vapour pressure deficit of the air, in mbar, from the STICS function get_dsat (utilities/climate/climate_utils.f90 l. 111-115): dsat = max(0, e_sat(T) - e_a), where e_sat is the same Alt (1978) tvar used for the slope and e_a is the measured vapour pressure. Two consequences matter for the AgMIP ET2 comparison. First, the deficit is computed at the mean daily temperature, not as the FAO-56 average of the deficits at Tmax and Tmin, which biases it low whenever the diurnal range is wide. Second, the floor at zero is active on saturated days and makes the aerodynamic term of the Penman formula vanish rather than go negative. The saturation vapour pressure is also returned, so a caller can recover the deficit convention it needs. Reported as VPD in the protocol, which asks for kPa: divide by 10." ;}
        }

        public string URL
        {
            get { return "" ;}
        }

        public string Domain
        {
            get { return "";}
        }

        public string ModelType
        {
            get { return "";}
        }

        public bool IsContext
        {
            get { return false;}
        }

        public IList<int> TimeStep
        {
            get
            {
                IList<int> ts = new List<int>();
                return ts;
            }
        }

        private  PublisherData _pd;
        public PublisherData PublisherData
        {
            get { return _pd;} 
        }

        private  void SetPublisherData()
        {
            _pd = new CRA.ModelLayer.MetadataTypes.PublisherData();
            _pd.Add("Creator", "Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "INRAE "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState),  typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary), typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationVapourPressure.CurrentValue=a.saturationVapourPressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r3 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit);
                if(r3.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationVapourPressure);
                if(r4.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.saturationVapourPressure.ValueType)){prc.AddCondition(r4);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.vapourPressure.CurrentValue=ex.vapourPressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.vapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.vapourPressure.ValueType)){prc.AddCondition(r2);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SticsPriestleyTaylorStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            double meanTemperature = ex.meanTemperature;
            double vapourPressure = ex.vapourPressure;
            double saturationDeficit;
            double saturationVapourPressure;
            saturationVapourPressure = tvar(meanTemperature);
            saturationDeficit = Math.Max(saturationVapourPressure - vapourPressure, 0.0);
            a.saturationDeficit= saturationDeficit;
            a.saturationVapourPressure= saturationVapourPressure;
        }
        public static double tvar(double temperature)
        {
            double res_cyml;
            double PI = 3.14159265;
            double DEGREES_PER_HALF_TURN = 180.0;
            double TVAR_SCALE = 6.1070;
            double TVAR_EXPONENT = 8.827;
            double TVAR_TEMPERATURE_DIVISOR = 3.0;
            res_cyml = TVAR_SCALE * Math.Pow((1.0 + (Math.Sqrt(2.0) * Math.Sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))), TVAR_EXPONENT);
            return res_cyml;
        }
    }
}