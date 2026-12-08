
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
using SticsPriestleyTaylor.DomainClass;
namespace SticsPriestleyTaylor.Strategies
{
    public class SlopeSaturationVapourPressure : IStrategySticsPriestleyTaylor
    {
        public SlopeSaturationVapourPressure()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous);
            pd1.PropertyName = "meanTemperature";
            pd1.PropertyType = (SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd1);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd2.PropertyName = "slopeVapourPressure";
            pd2.PropertyType = (SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure);
            _outputs0_0.Add(pd2);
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
            get { return "Slope of the saturation vapour pressure curve, in mbar degC-1. STICS does not differentiate its saturation vapour pressure function analytically: it takes the centred finite difference delt = tvar(T + 0.5) - tvar(T - 0.5) over one degree, identically in utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54. The underlying tvar (utilities/climate/climate_utils.f90 l. 71-76) is the Alt (1978) INRA empirical form e_sat(T) = 6.1070 * (1 + sqrt(2) * sin(rad(T / 3)))**8.827, not Magnus or Tetens, so both the slope and its temperature dependence differ slightly from the FAO-56 expression that most other AgMIP ET2 platforms use. The one-degree difference quotient is itself a small approximation of the derivative, second order in the step, and is reproduced here as coded rather than improved. Reported as SLOPE in the protocol, which asks for kPa degC-1: divide by 10." ;}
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
            return new List<Type>() {  typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState),  typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState), typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate), typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary), typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.


        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {
        }

        public string TestPostConditions(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r2 = new RangeBasedCondition(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r2);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPriestleyTaylor, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r1);}
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPriestleyTaylor, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SticsPriestleyTaylor, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s, SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1, SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r, SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex)
        {
            double meanTemperature = ex.meanTemperature;
            double slopeVapourPressure;
            slopeVapourPressure = tvar(meanTemperature + 0.5) - tvar(meanTemperature - 0.5);
            a.slopeVapourPressure= slopeVapourPressure;
        }
        public static double tvar(double temperature)
        {
            double res_cyml;
            res_cyml = 6.1070 * Math.Pow((1.0 + (Math.Sqrt(2.0) * Math.Sin(temperature / 3.0 * (3.14159265 / 180.0)))), 8.827);
            return res_cyml;
        }
    }
}