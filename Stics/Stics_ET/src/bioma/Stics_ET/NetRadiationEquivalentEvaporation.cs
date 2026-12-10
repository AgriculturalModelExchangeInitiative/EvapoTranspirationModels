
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
    public class NetRadiationEquivalentEvaporation : IStrategySticsPriestleyTaylorStd
    {
        public NetRadiationEquivalentEvaporation()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = 2.5;
            v1.Description = "latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43";
            v1.Id = 0;
            v1.MaxValue = 3;
            v1.MinValue = 2;
            v1.Name = "latentHeat";
            v1.Size = 1;
            v1.Units = "MJ kg-1";
            v1.URL = "";
            v1.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v1.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v1);
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd1.PropertyName = "netRadiation";
            pd1.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation);
            _inputs0_0.Add(pd1);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd2.PropertyName = "netRadiationEquivalentEvaporation";
            pd2.PropertyType = (SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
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
            get { return "One division, net radiation over the latent heat of vaporisation, turning an energy flux in MJ m-2 d-1 into the depth of water that flux would evaporate, in mm d-1. FAO-56 calls the result the equivalent evaporation and writes the division as the factor 0.408, which is 1 / 2.45; STICS embeds it in calceeq (utilities/climate/calceeq.f90 l. 35) with the constant 2.5, so 0.400, a 2 percent difference. This unit exists so that a composition can be driven by the AgMIP Wheat ET study 2 NETRAD column, which is given in MJ m-2 d-1, while the STICS Priestley-Taylor chain downstream consumes a water depth. Without it the division falls to the caller, where forgetting it does not fail but returns a potential evapotranspiration about 2.5 times too large. It is also the only place where the protocol LAMBDA level acts on that chain, the 2.5 MJ kg-1 of calceeq being replaced by the supplied value. Note that this is a unit conversion of one and the same quantity, not a change of formulation: it does not make a Brunt-based net radiation comparable with the Antonioletti and Brisson one that NetRadiationEquilibrium computes, which is a different number for a different reason." ;}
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

        public double latentHeat
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("latentHeat");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'latentHeat' not found (or found null) in strategy 'NetRadiationEquivalentEvaporation'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("latentHeat");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'latentHeat' not found in strategy 'NetRadiationEquivalentEvaporation'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            latentHeatVarInfo.Name = "latentHeat";
            latentHeatVarInfo.Description = "latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43";
            latentHeatVarInfo.MaxValue = 3;
            latentHeatVarInfo.MinValue = 2;
            latentHeatVarInfo.DefaultValue = 2.5;
            latentHeatVarInfo.Units = "MJ kg-1";
            latentHeatVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _latentHeatVarInfo = new VarInfo();
        public static VarInfo latentHeatVarInfo
        {
            get { return _latentHeatVarInfo;} 
        }

        public string TestPostConditions(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation.CurrentValue=a.netRadiationEquivalentEvaporation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r3 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation);
                if(r3.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.netRadiationEquivalentEvaporation.ValueType)){prc.AddCondition(r3);}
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
                SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation.CurrentValue=ex.netRadiation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.netRadiation.ValueType)){prc.AddCondition(r1);}
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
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
            double netRadiation = ex.netRadiation;
            double netRadiationEquivalentEvaporation;
            netRadiationEquivalentEvaporation = netRadiation / latentHeat;
            a.netRadiationEquivalentEvaporation= netRadiationEquivalentEvaporation;
        }
    }
}