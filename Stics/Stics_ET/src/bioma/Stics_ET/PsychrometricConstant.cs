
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
    public class PsychrometricConstant : IStrategySticsPriestleyTaylorStd
    {
        public PsychrometricConstant()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = 1000.0;
            v1.Description = "atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm";
            v1.Id = 0;
            v1.MaxValue = 1100;
            v1.MinValue = 500;
            v1.Name = "atmosphericPressure";
            v1.Size = 1;
            v1.Units = "mbar";
            v1.URL = "";
            v1.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v1.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v1);
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd1.PropertyName = "psychrometricConstant";
            pd1.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd1);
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
            get { return "Psychrometric constant gamma = 0.65 * P_patm / 1000, in mbar degC-1, written with those literal coefficients in two places in STICS, utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52, so the Penman and the Priestley-Taylor paths share it exactly. The 0.65 lumps the specific heat of air, the ratio of molecular weights of water vapour and dry air, and the latent heat of vaporisation at a fixed reference value; it is therefore not recomputed when the latent heat is made to vary, which is a known internal inconsistency of the formulation and not something this translation corrects. The pressure is a STICS station parameter, constant over a simulation, so this output is constant too. Reported as PSYCON in the AgMIP ET2 protocol, which asks for kPa degC-1: divide by 10." ;}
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

        public double atmosphericPressure
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("atmosphericPressure");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'atmosphericPressure' not found (or found null) in strategy 'PsychrometricConstant'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("atmosphericPressure");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'atmosphericPressure' not found in strategy 'PsychrometricConstant'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            atmosphericPressureVarInfo.Name = "atmosphericPressure";
            atmosphericPressureVarInfo.Description = "atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm";
            atmosphericPressureVarInfo.MaxValue = 1100;
            atmosphericPressureVarInfo.MinValue = 500;
            atmosphericPressureVarInfo.DefaultValue = 1000.0;
            atmosphericPressureVarInfo.Units = "mbar";
            atmosphericPressureVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _atmosphericPressureVarInfo = new VarInfo();
        public static VarInfo atmosphericPressureVarInfo
        {
            get { return _atmosphericPressureVarInfo;} 
        }

        public string TestPostConditions(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r2 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant);
                if(r2.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r2);}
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
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("atmosphericPressure")));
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
            double psychrometricConstant;
            double PSYCHROMETRIC_AT_REFERENCE_PRESSURE = 0.65;
            double REFERENCE_PRESSURE = 1000.0;
            psychrometricConstant = PSYCHROMETRIC_AT_REFERENCE_PRESSURE * atmosphericPressure / REFERENCE_PRESSURE;
            a.psychrometricConstant= psychrometricConstant;
        }
    }
}