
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
using SticsPenman.DomainClass;
namespace SticsPenman.Strategies
{
    public class SaturationVapourPressureDeficit : IStrategySticsPenman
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
            pd1.DomainClassType = typeof(SticsPenman.DomainClass.SticsPenmanExogenous);
            pd1.PropertyName = "meanTemperature";
            pd1.PropertyType = (SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPenman.DomainClass.SticsPenmanExogenous);
            pd2.PropertyName = "vapourPressure";
            pd2.PropertyType = (SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure);
            _inputs0_0.Add(pd2);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd3.PropertyName = "saturationDeficit";
            pd3.PropertyType = (SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit);
            _outputs0_0.Add(pd3);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd4.PropertyName = "saturationVapourPressure";
            pd4.PropertyType = (SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure);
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
            return new List<Type>() {  typeof(SticsPenman.DomainClass.SticsPenmanState),  typeof(SticsPenman.DomainClass.SticsPenmanState), typeof(SticsPenman.DomainClass.SticsPenmanRate), typeof(SticsPenman.DomainClass.SticsPenmanAuxiliary), typeof(SticsPenman.DomainClass.SticsPenmanExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(SticsPenman.DomainClass.SticsPenmanState s,SticsPenman.DomainClass.SticsPenmanState s1,SticsPenman.DomainClass.SticsPenmanRate r,SticsPenman.DomainClass.SticsPenmanAuxiliary a,SticsPenman.DomainClass.SticsPenmanExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure.CurrentValue=a.saturationVapourPressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r3 = new RangeBasedCondition(SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit);
                if(r3.ApplicableVarInfoValueTypes.Contains( SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure);
                if(r4.ApplicableVarInfoValueTypes.Contains( SticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.saturationVapourPressure.ValueType)){prc.AddCondition(r4);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPenman, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SticsPenman.DomainClass.SticsPenmanState s,SticsPenman.DomainClass.SticsPenmanState s1,SticsPenman.DomainClass.SticsPenmanRate r,SticsPenman.DomainClass.SticsPenmanAuxiliary a,SticsPenman.DomainClass.SticsPenmanExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure.CurrentValue=ex.vapourPressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure.ValueType)){prc.AddCondition(r2);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPenman, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SticsPenman.DomainClass.SticsPenmanState s,SticsPenman.DomainClass.SticsPenmanState s1,SticsPenman.DomainClass.SticsPenmanRate r,SticsPenman.DomainClass.SticsPenmanAuxiliary a,SticsPenman.DomainClass.SticsPenmanExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SticsPenman, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SticsPenman.DomainClass.SticsPenmanState s, SticsPenman.DomainClass.SticsPenmanState s1, SticsPenman.DomainClass.SticsPenmanRate r, SticsPenman.DomainClass.SticsPenmanAuxiliary a, SticsPenman.DomainClass.SticsPenmanExogenous ex)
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
            res_cyml = 6.1070 * Math.Pow((1.0 + (Math.Sqrt(2.0) * Math.Sin(temperature / 3.0 * (3.14159265 / 180.0)))), 8.827);
            return res_cyml;
        }
    }
}