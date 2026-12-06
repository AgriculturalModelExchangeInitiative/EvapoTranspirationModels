
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SticsPriestleyTaylor.DomainClass
                                {
                                    public class SticsPriestleyTaylorRateVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _referenceEvapotranspiration = new VarInfo();

                                        static SticsPriestleyTaylorRateVarInfo()
                                        {
                                            SticsPriestleyTaylorRateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPriestleyTaylorRate Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPriestleyTaylorRate";}
                                        }

                                        public static  VarInfo referenceEvapotranspiration
                                        {
                                            get { return _referenceEvapotranspiration;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _referenceEvapotranspiration.Name = "referenceEvapotranspiration";
                                            _referenceEvapotranspiration.Description = "Priestley-Taylor reference evapotranspiration; STICS tetp";
                                            _referenceEvapotranspiration.MaxValue = 30;
                                            _referenceEvapotranspiration.MinValue = 0;
                                            _referenceEvapotranspiration.DefaultValue = -1D;
                                            _referenceEvapotranspiration.Units = "mm d-1";
                                            _referenceEvapotranspiration.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }