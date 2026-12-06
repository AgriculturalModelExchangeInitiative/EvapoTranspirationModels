
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SticsPenman.DomainClass
        {
            public class SticsPenmanRate : ICloneable, IDomainClass
            {
                private double _referenceEvapotranspiration;
                private ParametersIO _parametersIO;

                public SticsPenmanRate()
                {
                    _parametersIO = new ParametersIO(this);
                }

                public SticsPenmanRate(SticsPenmanRate toCopy, bool copyAll) // copy constructor 
                {
                    if (copyAll)
                    {
                                referenceEvapotranspiration = toCopy.referenceEvapotranspiration;
                            }
                        }

                        public double referenceEvapotranspiration
    {
        get { return this._referenceEvapotranspiration; }
        set { this._referenceEvapotranspiration= value; } 
    }

                        public string Description
                        {
                            get { return "SticsPenmanRate of the component";}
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
                             _referenceEvapotranspiration = default(double);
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