
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorStd.DomainClass
        {
            public class SticsPriestleyTaylorStdRate : ICloneable, IDomainClass
            {
                private double _potentialEvapotranspiration;
                private ParametersIO _parametersIO;

                public SticsPriestleyTaylorStdRate()
                {
                    _parametersIO = new ParametersIO(this);
                }

                public SticsPriestleyTaylorStdRate(SticsPriestleyTaylorStdRate toCopy, bool copyAll) // copy constructor 
                {
                    if (copyAll)
                    {
                                potentialEvapotranspiration = toCopy.potentialEvapotranspiration;
                            }
                        }

                        public double potentialEvapotranspiration
    {
        get { return this._potentialEvapotranspiration; }
        set { this._potentialEvapotranspiration= value; } 
    }

                        public string Description
                        {
                            get { return "SticsPriestleyTaylorStdRate of the component";}
                        }

                        public string URL
                        {
                            get { return "http://" ;}
                        }

                        public virtual IDictionary<string, PropertyInfo> PropertiesDescription
                        {
                            get { return _parametersIO.GetCachedProperties(typeof(IDomainClass));}
                        }

                        public virtual Boolean ClearValues()
                        {
                             _potentialEvapotranspiration = default(double);
                            return true;
                        }

                        public virtual Object Clone()
                        {
                            IDomainClass myclass = (IDomainClass) this.MemberwiseClone();
                            _parametersIO.PopulateClonedCopy(myclass);
                            return myclass;
                        }
                    }
                }