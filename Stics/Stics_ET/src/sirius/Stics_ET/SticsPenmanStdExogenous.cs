
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanStd.DomainClass
                        {
                            public class SticsPenmanStdExogenous : ICloneable, IDomainClass
                            {
                                private double _windSpeed;
                                private ParametersIO _parametersIO;

                                public SticsPenmanStdExogenous()
                                {
                                    _parametersIO = new ParametersIO(this);
                                }

                                public SticsPenmanStdExogenous(SticsPenmanStdExogenous toCopy, bool copyAll) // copy constructor 
                                {
                                    if (copyAll)
                                    {
                                                windSpeed = toCopy.windSpeed;
                                            }
                                        }

                                        public double windSpeed
    {
        get { return this._windSpeed; }
        set { this._windSpeed= value; } 
    }

                                        public string Description
                                        {
                                            get { return "SticsPenmanStdExogenous of the component";}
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
                                             _windSpeed = default(double);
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