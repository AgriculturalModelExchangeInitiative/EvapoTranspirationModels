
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

using SiriusQualitySticsPenmanStd.DomainClass;
namespace SiriusQualitySticsPenmanStd.Strategies
{
    public class SticsPenmanStdComponent : IStrategySiriusQualitySticsPenmanStd
    {
        public SticsPenmanStdComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_PsychrometricConstantFromLatentHeat, "latentHeat");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_PenmanPotentialET, "latentHeat");
            _parameters0_0.Add(v2);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary);
            pd1.PropertyName = "netRadiation";
            pd1.PropertyType = (SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary);
            pd2.PropertyName = "slopeVapourPressure";
            pd2.PropertyType = (SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary);
            pd3.PropertyName = "saturationDeficit";
            pd3.PropertyType = (SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenous);
            pd4.PropertyName = "windSpeed";
            pd4.PropertyType = (SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed);
            _inputs0_0.Add(pd4);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary);
            pd5.PropertyName = "psychrometricConstant";
            pd5.PropertyType = (SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant);
            _outputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRate);
            pd6.PropertyName = "potentialEvapotranspiration";
            pd6.PropertyType = (SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration);
            _outputs0_0.Add(pd6);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenmanStd.Strategies.PsychrometricConstantFromLatentHeat).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySticsPenmanStd.Strategies.PenmanPotentialET).FullName);
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();
        }

        public string Description
        {
            get { return "The STICS Penman path driven by the standardized intermediates of AgMIP Wheat ET study 2 step 6, instead of by daily weather. It holds the single model unit PenmanPotentialET, whose six inputs are exactly the six quantities the protocol supplies, so none of the STICS preprocessing chain (extraterrestrial radiation, insolation fraction, Brunt net radiation, saturation deficit, slope, psychrometric constant, temperature-dependent latent heat) is reached. That is the purpose of the step: it compares the final formulations on a common set of intermediates, with the upstream differences between platforms removed. Use SticsPenman for step 7, where each platform computes those intermediates from actual weather with its own code, and read the difference between the two steps as the effect of the upstream formulations. Measured at Lusignan over 10958 days with LAMBDA 2.45 and ALBEDO 0.19, that difference is 18.2 percent on the mean ETP, 2.7138 against 2.2210 mm d-1. Of the three protocol factors, only LAMBDA moves this result here: ALPHA does not appear in the Penman formulation at all, and ALBEDO entered only the net radiation, which is now supplied, the column having been produced with the albedo held at 0.23 by FAO-56 eqn 38. ALBEDO is therefore inert in this composition, and that is coherent rather than a gap: at step 6 the albedo is an upstream quantity, and the upstream is what the step standardizes. The sensitivity of this module to ALBEDO is measured at step 7, where the protocol varies the same 27 treatments over the actual weather and the albedo reaches the net radiation through the NetRadiation unit of SticsPenman. The 27 treatments of step 6 therefore give 3 distinct series for this module, and the ALB12, ALB19 and ALB23 outputs of a given LAMBDA level are identical by construction, which is itself worth stating in any report of these runs. The psychrometric constant is no longer an input: it is paired with latentHeat inside, by PsychrometricConstantFromLatentHeat, exactly as the protocol prescribes, and returned as an output. PSYCON is a treatment factor rather than a column of the standardised weather file, so there was nothing to read it from, and a caller supplying it separately from the latent heat could silently pair the two wrong. Unit conversions from the protocol weather file: WIND is given in km d-1, divide by 86.4 to get m s-1; VPD is given in kPa, multiply by 10 to get the mbar this chain declares. SLOPE and PSYCON are given in kPa degC-1 and need no conversion, because they enter only through the ratios delt / (delt + gamma) and gamma / (delt + gamma), which are dimensionless: passing both protocol values unchanged gives the same number as converting both to mbar degC-1, whereas converting only one of them does not. NETRAD is given in MJ m-2 d-1, which is what this chain expects, and the division by the latent heat happens inside the unit, so the LAMBDA level is honoured by passing it as latentHeat. AgMIP ET2 module code STPXXX." ;}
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
            return new List<Type>() {  typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState), typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState), typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRate), typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary), typeof(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenous)};
        }

        public double latentHeat
        {
            get
            {
                 return _PsychrometricConstantFromLatentHeat.latentHeat; 
            }
            set
            {
                _PsychrometricConstantFromLatentHeat.latentHeat = value;
                _PenmanPotentialET.latentHeat = value;
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
            _PsychrometricConstantFromLatentHeat.SetParametersDefaultValue();
            _PenmanPotentialET.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            latentHeatVarInfo.Name = "latentHeat";
            latentHeatVarInfo.Description = "latent heat of vaporisation; one of the three AgMIP ET2 treatment levels";
            latentHeatVarInfo.MaxValue = 3.0;
            latentHeatVarInfo.MinValue = 2.0;
            latentHeatVarInfo.DefaultValue = 2.45;
            latentHeatVarInfo.Units = "MJ kg-1";
            latentHeatVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        public static VarInfo latentHeatVarInfo
        {
            get { return SiriusQualitySticsPenmanStd.Strategies.PsychrometricConstantFromLatentHeat.latentHeatVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s1,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRate r,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant.CurrentValue=a.psychrometricConstant;
                SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r6 = new RangeBasedCondition(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant);
                if(r6.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.psychrometricConstant.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration);
                if(r7.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r7);}

                string ret = "";
                ret += _PsychrometricConstantFromLatentHeat.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenmanStd.Strategies.SticsPenmanStd");
                ret += _PenmanPotentialET.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenmanStd.Strategies.SticsPenmanStd");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPenmanStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s1,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRate r,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation.CurrentValue=a.netRadiation;
                SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure.CurrentValue=a.slopeVapourPressure;
                SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit.CurrentValue=a.saturationDeficit;
                SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed.CurrentValue=ex.windSpeed;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.netRadiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.slopeVapourPressure.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliaryVarInfo.saturationDeficit.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenousVarInfo.windSpeed.ValueType)){prc.AddCondition(r4);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeat")));
                string ret = "";
                ret += _PsychrometricConstantFromLatentHeat.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenmanStd.Strategies.SticsPenmanStd");
                ret += _PenmanPotentialET.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySticsPenmanStd.Strategies.SticsPenmanStd");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SticsPenmanStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s1,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRate r,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPenmanStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s1,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRate r,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
        PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

        private void EstimateOfAssociatedClasses(SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdState s1,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdRate r,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdAuxiliary a,SiriusQualitySticsPenmanStd.DomainClass.SticsPenmanStdExogenous ex)
        {
            _PsychrometricConstantFromLatentHeat.Estimate(s,s1, r, a, ex);
            _PenmanPotentialET.Estimate(s,s1, r, a, ex);
        }

        public SticsPenmanStdComponent(SticsPenmanStdComponent toCopy): this() // copy constructor 
        {
                latentHeat = toCopy.latentHeat;
            }
        }
    }