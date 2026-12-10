
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorOriginal.DomainClass
                                {
                                    public class SticsPriestleyTaylorOriginalRateVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _potentialEvapotranspiration = new VarInfo();

                                        static SticsPriestleyTaylorOriginalRateVarInfo()
                                        {
                                            SticsPriestleyTaylorOriginalRateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPriestleyTaylorOriginalRate Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPriestleyTaylorOriginalRate";}
                                        }

                                        public static  VarInfo potentialEvapotranspiration
                                        {
                                            get { return _potentialEvapotranspiration;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _potentialEvapotranspiration.Name = "potentialEvapotranspiration";
                                            _potentialEvapotranspiration.Description = "Priestley-Taylor potential evapotranspiration; STICS tetp";
                                            _potentialEvapotranspiration.MaxValue = 30;
                                            _potentialEvapotranspiration.MinValue = 0;
                                            _potentialEvapotranspiration.DefaultValue = -1D;
                                            _potentialEvapotranspiration.Units = "mm d-1";
                                            _potentialEvapotranspiration.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }