
# -*- coding: latin-1 -*-
# This file has been generated at Thu Dec 10 10:31:42 2026

from openalea.core import *


__name__ = 'amei.stics.et'

__editable__ = True
__version__ = '0.0.1'
__license__ = 'CECILL-C'
__authors__ = 'AMEI Consortium'
__institutes__ = ''
__description__ = 'CropML Model library.'
__url__ = 'http://crop2ml.org'
__icon__ = ''
__alias__ = ['SticsPriestleyTaylorStd']


__all__ = ['netradiationequivalentevaporation_model_netradiationequivalentevaporation', 'psychrometricconstantfromlatentheat_model_psychrometricconstantfromlatentheat', 'equilibriumevaporation_model_equilibriumevaporation', 'priestleytaylorpotentialet_model_priestleytaylorpotentialet', 'SticsPriestleyTaylorStd']



netradiationequivalentevaporation_model_netradiationequivalentevaporation = Factory(name='NetRadiationEquivalentEvaporation',
                authors='AMEI Consortium (wralea authors)',
                description='One division, net radiation over the latent heat of vaporisation, turning an energy flux in MJ m-2 d-1 into the depth of water that flux would evaporate, in mm d-1. FAO-56 calls the result the equivalent evaporation and writes the division as the factor 0.408, which is 1 / 2.45; STICS embeds it in calceeq (utilities/climate/calceeq.f90 l. 35) with the constant 2.5, so 0.400, a 2 percent difference. This unit exists so that a composition can be driven by the AgMIP Wheat ET study 2 NETRAD column, which is given in MJ m-2 d-1, while the STICS Priestley-Taylor chain downstream consumes a water depth. Without it the division falls to the caller, where forgetting it does not fail but returns a potential evapotranspiration about 2.5 times too large. It is also the only place where the protocol LAMBDA level acts on that chain, the 2.5 MJ kg-1 of calceeq being replaced by the supplied value. Note that this is a unit conversion of one and the same quantity, not a change of formulation: it does not make a Brunt-based net radiation comparable with the Antonioletti and Brisson one that NetRadiationEquilibrium computes, which is a different number for a different reason.',
                category='Unclassified',
                nodemodule='netradiationequivalentevaporation',
                nodeclass='model_netradiationequivalentevaporation',
                inputs=[{'name': 'netRadiation', 'interface': IFloat(min=-20, max=40, step=1.000000), 'value': 4.8096}, {'name': 'latentHeat', 'interface': IFloat(min=2, max=3, step=1.000000), 'value': 2.5}],
                outputs=[{'name': 'netRadiationEquivalentEvaporation', 'interface': IFloat(min=-10, max=30, step=1.000000)}],
                widgetmodule=None,
                widgetclass=None,
               )




psychrometricconstantfromlatentheat_model_psychrometricconstantfromlatentheat = Factory(name='PsychrometricConstantFromLatentHeat',
                authors='AMEI Consortium (wralea authors)',
                description="Gives the psychrometric constant that the AgMIP ET2 protocol pairs with each of its three latent-heat levels, so that no caller has to carry the pairing. The protocol prescribes the three couples outright, lambda 2.45 / 2.49 / 2.43 MJ kg-1 with PSYCON 0.0648 / 0.0637 / 0.0653 kPa degC-1, and this unit returns them to the digit, converted to the mbar degC-1 that the STICS chain uses. No continuous formula reproduces all three exactly: each couple implies a slightly different pressure through FAO-56 eqn 8, 97.481 / 97.391 / 97.432 kPa, because the prescribed values are rounded to four decimals. The levels are therefore matched, not computed, and matched exactly: the study prescribes the latent heat, so lambda reaches this unit as the very constant one of the three levels was written with, and no tolerance is needed to recognise it. Anything else is not a protocol level. Outside the three levels the unit returns -1, which is outside the declared range and cannot be mistaken for a psychrometric constant. It does not fall back to FAO-56 eqn 8: a continuous formula reaches the prescribed values only to 0.05 per cent, so it would answer a protocol level with a number that is not the protocol's, and it would hide the one case this unit must make loud. The study prescribes the latent heat, so lambda is always one of the three levels; a value that is not says the caller has left the exercise, most likely by letting LatentHeatOfVaporization compute the latent heat from the daily temperature, and that is worth stopping on rather than smoothing over. This unit replaces PsychrometricConstant wherever the latent heat is a treatment factor: the 0.65 of the STICS formula lumps in a fixed latent heat, so varying lambda while leaving gamma on 0.65 * P / 1000 is internally inconsistent, which is exactly what the protocol pairing repairs.",
                category='Unclassified',
                nodemodule='psychrometricconstantfromlatentheat',
                nodeclass='model_psychrometricconstantfromlatentheat',
                inputs=[{'name': 'latentHeat', 'interface': IFloat(min=2, max=3, step=1.000000), 'value': 2.45}],
                outputs=[{'name': 'psychrometricConstant', 'interface': IFloat(min=-1, max=1, step=1.000000)}],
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




SticsPriestleyTaylorStd = CompositeNodeFactory(name='SticsPriestleyTaylorStd',
                             description=('\n'
 '\n'
 '    STICS Priestley-Taylor potential evapotranspiration from standardized '
 'inputs\n'
 '    -Version: 1.0  -Time step: 1\n'
 '    Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)\n'
 '    Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, '
 '81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths '
 'relative to stics/src/: utilities/climate/calceeq.f90 l. 35 and l. 38, and '
 'initializations/iniclim.f90 l. 469 and l. 480-483 (alpha and clamp)\n'
 '    Institution: INRAE\n'
 '    ExtendedDescription: The STICS Priestley-Taylor path driven by the '
 'standardized intermediates of AgMIP Wheat ET study 2 step 6, instead of by '
 'daily weather. Its five inputs are protocol columns and factor levels as '
 'they are given, with no arithmetic left to the caller: NETRAD in MJ m-2 d-1, '
 'the LAMBDA level, SLOPE, PSYCON and ALPHA. Three units: '
 'NetRadiationEquivalentEvaporation divides the net radiation by the latent '
 'heat, since the STICS chain downstream consumes a water depth, then '
 'EquilibriumEvaporation and PriestleyTaylorPotentialET. That first unit is '
 'also where the LAMBDA level acts, the 2.5 MJ kg-1 that STICS embeds in '
 'calceeq being replaced by the supplied value; earlier versions of this '
 'composition left the division to the caller, where forgetting it returned a '
 'result about 2.5 times too large without failing. The composition stops '
 'short of NetRadiationEquilibrium, which is where the STICS-specific '
 'Antonioletti and Brisson net radiation is computed; albedo, the transmission '
 'coefficient and the net longwave constant therefore do not appear here at '
 'all. Use SticsPriestleyTaylor for step 7, where the net radiation is '
 'computed from the actual weather by that unit, and read the difference '
 'between the two steps as the effect of the upstream formulations. Measured '
 'at Lusignan over 10958 days with LAMBDA 2.45 and ALBEDO 0.19, that '
 'difference is 4.2 percent on the mean ETP, 2.1657 against 2.0750 mm d-1. '
 'ALBEDO is inert in this composition, since the only route by which it could '
 'act is the net radiation, which is now supplied, the column having been '
 'produced with the albedo held at 0.23 by FAO-56 eqn 38. That is coherent '
 'rather than a gap: at step 6 the albedo is an upstream quantity, and the '
 'upstream is what the step standardizes. The sensitivity of this module to '
 'ALBEDO is measured at step 7, where the protocol varies the same 27 '
 'treatments over the actual weather and the albedo reaches the net radiation '
 'as the constant alb of calceeq.f90 l. 29. The albedo can only ever act there '
 'and nowhere else: calceeq(t, rg, P_patm) takes no net radiation argument, '
 'rnet being a local variable at l. 20, and the whole ET series is precomputed '
 'in one pass over the weather file at iniclim.f90 l. 272 and l. 468, before '
 'any plant is simulated, so the LAI-dependent albedo that the protocol '
 'parameter file envisages is unreachable in this model. The 27 treatments of '
 'step 6 therefore give 9 distinct series for this module, ALPHA and LAMBDA '
 'being the two that move it, and the ALB12, ALB19 and ALB23 outputs of a '
 'given pair are identical by construction, which is itself worth stating in '
 'any report of these runs. The psychrometric constant is no longer an input: '
 'it is paired with latentHeat inside, by PsychrometricConstantFromLatentHeat, '
 'exactly as the protocol prescribes, and returned as an output. PSYCON is a '
 'treatment factor rather than a column of the standardised weather file, so '
 'there was nothing to read it from, and a caller supplying it separately from '
 'the latent heat could silently pair the two wrong. No unit conversion is '
 'needed: NETRAD is in MJ m-2 d-1 as the first unit expects, and SLOPE and '
 'PSYCON are in kPa degC-1 and may be passed unchanged, because they enter '
 'only through the ratio delt / (delt + gamma), which is dimensionless, so '
 'passing both protocol values as they are gives the same number as converting '
 'both to mbar degC-1, whereas converting only one of them does not. AgMIP ET2 '
 'module code STPTXX.\n'
 '    ShortDescription: STICS Priestley-Taylor potential evapotranspiration '
 'computed from the standardized intermediates of AgMIP ET2 step 6. Takes the '
 'protocol NETRAD, lambda, SLOPE, PSYCON and ALPHA as given, with no '
 'conversion to do. ALBEDO is inert here and is measured at step 7.\n'),
                             category='',
                             doc='',
                             inputs=[  {  'interface': IFloat(min=-20, max=40, step=1.000000),
      'name': 'netRadiation',
      'value': 4.8096},
   {  'interface': IFloat(min=2, max=3, step=1.000000),
      'name': 'latentHeat',
      'value': 2.45},
   {  'interface': IFloat(min=0, max=100, step=1.000000),
      'name': 'slopeVapourPressure',
      'value': 1.0975},
   {  'interface': IFloat(min=0, max=3, step=1.000000),
      'name': 'alphaPT',
      'value': 1.26}],
                             outputs=[  {  'interface': IFloat(min=-10, max=30, step=1.000000),
      'name': 'netRadiationEquivalentEvaporation'},
   {  'interface': IFloat(min=-1, max=1, step=1.000000),
      'name': 'psychrometricConstant'},
   {  'interface': IFloat(min=-10, max=30, step=1.000000),
      'name': 'equilibriumEvaporation'},
   {  'interface': IFloat(min=0, max=30, step=1.000000),
      'name': 'potentialEvapotranspiration'}],
                             elt_factory={  2: ('amei.stics.et', 'NetRadiationEquivalentEvaporation'),
   3: ('amei.stics.et', 'PsychrometricConstantFromLatentHeat'),
   4: ('amei.stics.et', 'EquilibriumEvaporation'),
   5: ('amei.stics.et', 'PriestleyTaylorPotentialET')},
                             elt_connections={  98107170489576: (2, 0, '__out__', 0),
   98107170489608: (3, 0, '__out__', 1),
   98107170489640: (4, 0, '__out__', 2),
   98107170489672: (5, 0, '__out__', 3),
   98107170489704: ('__in__', 0, 2, 0),
   98107170489736: ('__in__', 1, 2, 1),
   98107170489768: ('__in__', 1, 3, 0),
   98107170489800: ('__in__', 2, 4, 0),
   98107170489832: ('__in__', 3, 5, 1),
   98107170489864: (2, 0, 4, 2),
   98107170489896: (3, 0, 4, 1),
   98107170489928: (4, 0, 5, 0)},
                             elt_data={  2: {  'block': False,
         'caption': 'NetRadiationEquivalentEvaporation',
         'delay': 0,
         'hide': True,
         'id': 2,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -93,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   3: {  'block': False,
         'caption': 'PsychrometricConstantFromLatentHeat',
         'delay': 0,
         'hide': True,
         'id': 3,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': -30.5,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   4: {  'block': False,
         'caption': 'EquilibriumEvaporation',
         'delay': 0,
         'hide': True,
         'id': 4,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 32.0,
         'posy': 125.0,
         'priority': 0,
         'use_user_color': True,
         'user_application': None,
         'user_color': None},
   5: {  'block': False,
         'caption': 'PriestleyTaylorPotentialET',
         'delay': 0,
         'hide': True,
         'id': 5,
         'lazy': True,
         'port_hide_changed': set(),
         'posx': 94.5,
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
                             elt_value={2: [], 3: [], 4: [], 5: [], '__in__': [], '__out__': []},
                             elt_ad_hoc={  2: {'position': [-93, 125.0], 'userColor': None, 'useUserColor': True},
   3: {'position': [-30.5, 125.0], 'userColor': None, 'useUserColor': True},
   4: {'position': [32.0, 125.0], 'userColor': None, 'useUserColor': True},
   5: {'position': [94.5, 125.0], 'userColor': None, 'useUserColor': True},
   '__in__': {'position': [250.0, 0], 'userColor': None, 'useUserColor': True},
   '__out__': {'position': [250.0, 500], 'userColor': None, 'useUserColor': True}},
                             lazy=True,
                             eval_algo=None,
                             )




