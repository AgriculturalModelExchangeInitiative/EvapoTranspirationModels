
# -*- coding: latin-1 -*-
# This file has been generated at Tue Dec  8 14:29:25 2026

from openalea.core import *


__name__ = 'amei.stics.et.priestleytaylor'

__editable__ = True
__version__ = '0.0.1'
__license__ = 'CECILL-C'
__authors__ = 'AMEI Consortium'
__institutes__ = ''
__description__ = 'CropML Model library.'
__url__ = 'http://crop2ml.org'
__icon__ = ''
__alias__ = ['SticsPriestleyTaylor']


__all__ = ['psychrometricconstant_model_psychrometricconstant', 'slopesaturationvapourpressure_model_slopesaturationvapourpressure', 'netradiationequilibrium_model_netradiationequilibrium', 'equilibriumevaporation_model_equilibriumevaporation', 'priestleytaylorpotentialet_model_priestleytaylorpotentialet', 'SticsPriestleyTaylor']



psychrometricconstant_model_psychrometricconstant = Factory(name='PsychrometricConstant',
                authors='AMEI Consortium (wralea authors)',
                description='Psychrometric constant gamma = 0.65 * P_patm / 1000, in mbar degC-1, written with those literal coefficients in two places in STICS, utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52, so the Penman and the Priestley-Taylor paths share it exactly. The 0.65 lumps the specific heat of air, the ratio of molecular weights of water vapour and dry air, and the latent heat of vaporisation at a fixed reference value; it is therefore not recomputed when the latent heat is made to vary, which is a known internal inconsistency of the formulation and not something this translation corrects. The pressure is a STICS station parameter, constant over a simulation, so this output is constant too. Reported as PSYCON in the AgMIP ET2 protocol, which asks for kPa degC-1: divide by 10.',
                category='Unclassified',
                nodemodule='psychrometricconstant',
                nodeclass='model_psychrometricconstant',
                inputs=[{'name': 'atmosphericPressure', 'interface': IFloat(min=500, max=1100, step=1.000000), 'value': 1000.0}],
                outputs=[{'name': 'psychrometricConstant', 'interface': IFloat(min=0, max=1, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




slopesaturationvapourpressure_model_slopesaturationvapourpressure = Factory(name='SlopeSaturationVapourPressure',
                authors='AMEI Consortium (wralea authors)',
                description='Slope of the saturation vapour pressure curve, in mbar degC-1. STICS does not differentiate its saturation vapour pressure function analytically: it takes the centred finite difference delt = tvar(T + 0.5) - tvar(T - 0.5) over one degree, identically in utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54. The underlying tvar (utilities/climate/climate_utils.f90 l. 71-76) is the Alt (1978) INRA empirical form e_sat(T) = 6.1070 * (1 + sqrt(2) * sin(rad(T / 3)))**8.827, not Magnus or Tetens, so both the slope and its temperature dependence differ slightly from the FAO-56 expression that most other AgMIP ET2 platforms use. The one-degree difference quotient is itself a small approximation of the derivative, second order in the step, and is reproduced here as coded rather than improved. Reported as SLOPE in the protocol, which asks for kPa degC-1: divide by 10.',
                category='Unclassified',
                nodemodule='slopesaturationvapourpressure',
                nodeclass='model_slopesaturationvapourpressure',
                inputs=[{'name': 'meanTemperature', 'interface': IFloat(min=-50, max=60, step=1.000000), 'value': 15.0}],
                outputs=[{'name': 'slopeVapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




netradiationequilibrium_model_netradiationequilibrium = Factory(name='NetRadiationEquilibrium',
                authors='AMEI Consortium (wralea authors)',
                description='Net radiation of the Priestley-Taylor path, in mm d-1 rather than MJ m-2 d-1: STICS divides by a hard-coded latent heat of 2.5 MJ kg-1 inside the expression itself, rnet = (Rg * (1 - albedo) * 0.72 - 0.9504) / 2.5, with the albedo set to 0.20 on the preceding line (utilities/climate/calceeq.f90 l. 29 and l. 35). The relationship is the regional one of Antonioletti and Brisson. Its net longwave term is the single constant 0.9504 MJ m-2 d-1: it does not depend on temperature, on humidity or on cloudiness, unlike the Brunt term that the STICS Penman path and most other AgMIP ET2 platforms use. That is the main structural difference to look at in the code comparison, and it is why this output cannot be replaced by the protocol NETRAD column or compared with it directly. The shortwave transmission 0.72 and the longwave constant are exposed as inputs so the comparison can probe them, as is the albedo for the ALBEDO levels; the defaults reproduce STICS. Note that the embedded 2.5 MJ kg-1 is not affected by a prescribed lambda.',
                category='Unclassified',
                nodemodule='netradiationequilibrium',
                nodeclass='model_netradiationequilibrium',
                inputs=[{'name': 'globalRadiation', 'interface': IFloat(min=0, max=50, step=1.000000), 'value': 10.0}, {'name': 'albedo', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.2}, {'name': 'latentHeat', 'interface': IFloat(min=2, max=3, step=1.000000), 'value': 2.5}, {'name': 'transmissionCoefficient', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.72}, {'name': 'netLongwaveConstant', 'interface': IFloat(min=0, max=10, step=1.000000), 'value': 0.9504}],
                outputs=[{'name': 'netRadiationEquivalentEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




equilibriumevaporation_model_equilibriumevaporation = Factory(name='EquilibriumEvaporation',
                authors='AMEI Consortium (wralea authors)',
                description='Equilibrium evaporation, in mm d-1, the radiative part of the Penman partition taken alone: eeq = delt / (delt + gamma) * Rn, the last line of the STICS function calceeq (utilities/climate/calceeq.f90 l. 38). It is the evaporation that a large, wet, uniform surface would sustain if the air passing over it were in equilibrium with it, so that the aerodynamic term vanishes; Priestley and Taylor observed that real evaporation from such a surface exceeds it by a roughly constant factor, which is the alpha applied downstream. The net radiation entering here is already a water depth, so no division by a latent heat occurs in this component. Because gamma is built from a fixed atmospheric pressure and delt from the mean daily temperature alone, this output depends on the weather only through temperature and global radiation: no humidity, no wind.',
                category='Unclassified',
                nodemodule='equilibriumevaporation',
                nodeclass='model_equilibriumevaporation',
                inputs=[{'name': 'slopeVapourPressure', 'interface': IFloat(min=0, max=100, step=1.000000), 'value': 1.0975}, {'name': 'psychrometricConstant', 'interface': IFloat(min=0, max=1, step=1.000000), 'value': 0.65}, {'name': 'netRadiationEquivalentEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000), 'value': 1.9238}],
                outputs=[{'name': 'equilibriumEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




priestleytaylorpotentialet_model_priestleytaylorpotentialet = Factory(name='PriestleyTaylorPotentialET',
                authors='AMEI Consortium (wralea authors)',
                description='Potential evapotranspiration after Priestley and Taylor, in mm d-1, as the one multiplication tetp = eeq * P_alphapt applied to the equilibrium evaporation, then floored at zero (initializations/iniclim.f90 l. 469 and l. 480-483, inside the P_codeetp == ETP_PT branch at l. 471-484; STICS emits history message 202 when the floor is applied). P_alphapt is a STICS station parameter, 1.26 by default, and it is the only place where the advective part of the evaporative demand is represented in this path: there is no vapour pressure deficit and no wind speed anywhere in the chain. The result is a potential evapotranspiration, not a reference-crop ET0; no plant height, LAI or canopy resistance enters it. Unlike the Penman path, this one is sensitive to the protocol ALPHA levels, by construction linearly so. AgMIP ET2 module code STPTXX.',
                category='Unclassified',
                nodemodule='priestleytaylorpotentialet',
                nodeclass='model_priestleytaylorpotentialet',
                inputs=[{'name': 'equilibriumEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000), 'value': 1.2082}, {'name': 'alphaPT', 'interface': IFloat(min=0, max=3, step=1.000000), 'value': 1.26}],
                outputs=[{'name': 'potentialEvapotranspiration', 'interface': IFloat(min=0, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




SticsPriestleyTaylor = CompositeNodeFactory(name='SticsPriestleyTaylor',
                             description=('\n'
 '\n'
 '    STICS Priestley-Taylor potential evapotranspiration\n'
 '    -Version: 1.0  -Time step: 1\n'
 '    Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)\n'
 '    Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, '
 '81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths '
 'relative to stics/src/: utilities/climate/calceeq.f90 l. 11-41 (the whole '
 'function) and initializations/iniclim.f90 l. 468-483 (call site, alpha and '
 'clamp)\n'
 '    Institution: INRAE\n'
 '    ExtendedDescription: Potential evapotranspiration after Priestley and '
 'Taylor as implemented in STICS (station parameter P_codeetp = 4). AgMIP '
 'Wheat ET study 2 module code STPTXX. This is a potential ET, not a '
 'reference-crop ET0: no plant height, LAI or canopy resistance enters it. '
 'Inputs: meanTemperature (degC) and globalRadiation (MJ m-2 d-1) daily; '
 'atmosphericPressure (mbar), alphaPT, albedo, latentHeat (MJ kg-1), '
 'transmissionCoefficient and netLongwaveConstant (MJ m-2 d-1) as parameters. '
 'Five outputs, returned in call-chain order, with potentialEvapotranspiration '
 '(mm d-1) LAST, not first: psychrometricConstant, slopeVapourPressure, '
 'netRadiationEquivalentEvaporation, equilibriumEvaporation, '
 'potentialEvapotranspiration. Call with keyword arguments, or read the order '
 'from the OutputLink elements of this composition.\n'
 '    ShortDescription: Computes the STICS Priestley-Taylor potential '
 'evapotranspiration from daily weather, for the AgMIP Wheat ET2 exercise.\n'),
                             category='',
                             doc='',
                             inputs=[  {  'interface': IFloat(min=500, max=1100, step=1.000000),
      'name': 'atmosphericPressure',
      'value': 1000.0},
   {  'interface': IFloat(min=-50, max=60, step=1.000000),
      'name': 'meanTemperature',
      'value': 15.0},
   {  'interface': IFloat(min=0, max=50, step=1.000000),
      'name': 'globalRadiation',
      'value': 10.0},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'albedo',
      'value': 0.2},
   {  'interface': IFloat(min=2, max=3, step=1.000000),
      'name': 'latentHeat',
      'value': 2.5},
   {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'transmissionCoefficient',
      'value': 0.72},
   {  'interface': IFloat(min=0, max=10, step=1.000000),
      'name': 'netLongwaveConstant',
      'value': 0.9504},
   {  'interface': IFloat(min=0, max=3, step=1.000000),
      'name': 'alphaPT',
      'value': 1.26}],
                             outputs=[  {  'interface': IFloat(min=0, max=1, step=1.000000),
      'name': 'psychrometricConstant'},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'slopeVapourPressure'},
   {  'interface': IFloat(min=-10, max=30, step=1.000000),
      'name': 'netRadiationEquivalentEvaporation'},
   {  'interface': IFloat(min=-10, max=30, step=1.000000),
      'name': 'equilibriumEvaporation'},
   {  'interface': IFloat(min=0, max=30, step=1.000000),
      'name': 'potentialEvapotranspiration'}],
                             elt_factory={  2: ('amei.stics.et.priestleytaylor', 'PsychrometricConstant'),
   3: ('amei.stics.et.priestleytaylor', 'SlopeSaturationVapourPressure'),
   4: ('amei.stics.et.priestleytaylor', 'NetRadiationEquilibrium'),
   5: ('amei.stics.et.priestleytaylor', 'EquilibriumEvaporation'),
   6: ('amei.stics.et.priestleytaylor', 'PriestleyTaylorPotentialET')},
                             elt_connections={  99558299866344: (2, 0, '__out__', 0),
   99558299866376: (3, 0, '__out__', 1),
   99558299866408: (4, 0, '__out__', 2),
   99558299866440: (5, 0, '__out__', 3),
   99558299866472: (6, 0, '__out__', 4),
   99558299866504: ('__in__', 0, 2, 0),
   99558299866536: ('__in__', 1, 3, 0),
   99558299866568: ('__in__', 2, 4, 0),
   99558299866600: ('__in__', 3, 4, 1),
   99558299866632: ('__in__', 4, 4, 2),
   99558299866664: ('__in__', 5, 4, 3),
   99558299866696: ('__in__', 6, 4, 4),
   99558299866728: ('__in__', 7, 6, 1),
   99558299866760: (2, 0, 5, 1),
   99558299866792: (3, 0, 5, 0),
   99558299866824: (4, 0, 5, 2),
   99558299866856: (5, 0, 6, 0)},
                             elt_data={  2: {  'block': False,
         'caption': 'PsychrometricConstant',
         'delay': 0,
         'hide': True,
         'id': 2,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -83,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   3: {  'block': False,
         'caption': 'SlopeSaturationVapourPressure',
         'delay': 0,
         'hide': True,
         'id': 3,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -27.444444444444443,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   4: {  'block': False,
         'caption': 'NetRadiationEquilibrium',
         'delay': 0,
         'hide': True,
         'id': 4,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 28.111111111111114,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   5: {  'block': False,
         'caption': 'EquilibriumEvaporation',
         'delay': 0,
         'hide': True,
         'id': 5,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 1.1111111111111143,
         'posy': 250.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   6: {  'block': False,
         'caption': 'PriestleyTaylorPotentialET',
         'delay': 0,
         'hide': True,
         'id': 6,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 83.66666666666667,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   '__in__': {  'block': False,
                'caption': 'In',
                'delay': 0,
                'hide': True,
                'id': 0,
                'lazy': True,
                'port_hide_changed': set(),
                'posx': 250.0,
                'posy': 0,
                'priority': 0,
                'use_user_color': True,
                'user_application': None,
                'user_color': None},
   '__out__': {  'block': False,
                 'caption': 'Out',
                 'delay': 0,
                 'hide': True,
                 'id': 1,
                 'lazy': True,
                 'port_hide_changed': set(),
                 'posx': 250.0,
                 'posy': 500,
                 'priority': 0,
                 'use_user_color': True,
                 'user_application': None,
                 'user_color': None}},
                             elt_value={2: [], 3: [], 4: [], 5: [], 6: [], '__in__': [], '__out__': []},
                             elt_ad_hoc={  2: {'position': [-83, 125.0], 'userColor': None, 'useUserColor': True},
   3: {'position': [-27.444444444444443, 125.0], 'userColor': None, 'useUserColor': True},
   4: {'position': [28.111111111111114, 125.0], 'userColor': None, 'useUserColor': True},
   5: {'position': [1.1111111111111143, 250.0], 'userColor': None, 'useUserColor': True},
   6: {'position': [83.66666666666667, 125.0], 'userColor': None, 'useUserColor': True},
   '__in__': {'position': [250.0, 0], 'userColor': None, 'useUserColor': True},
   '__out__': {'position': [250.0, 500], 'userColor': None, 'useUserColor': True}},
                             lazy=True,
                             eval_algo=None,
                             )




