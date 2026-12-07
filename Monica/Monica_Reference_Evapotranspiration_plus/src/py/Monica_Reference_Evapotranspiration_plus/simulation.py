from . import AMEIRefETPlusComponent
import pandas as pd
import os

def simulation(datafile, vardata, params, init):
    rep = os.path.dirname(datafile)
    out = os.path.join(rep, 'output.csv')
    df = pd.read_csv(datafile, sep = ";")

    # inputs values
    t_global_radiation = df[vardata.loc[vardata["Variables"]=="global_radiation","Data columns"].iloc[0]].to_list()
    t_julian_day = df[vardata.loc[vardata["Variables"]=="julian_day","Data columns"].iloc[0]].to_list()
    t_sunshine_hours = df[vardata.loc[vardata["Variables"]=="sunshine_hours","Data columns"].iloc[0]].to_list()
    t_max_air_temperature = df[vardata.loc[vardata["Variables"]=="max_air_temperature","Data columns"].iloc[0]].to_list()
    t_min_air_temperature = df[vardata.loc[vardata["Variables"]=="min_air_temperature","Data columns"].iloc[0]].to_list()
    t_relative_humidity = df[vardata.loc[vardata["Variables"]=="relative_humidity","Data columns"].iloc[0]].to_list()
    t_mean_air_temperature = df[vardata.loc[vardata["Variables"]=="mean_air_temperature","Data columns"].iloc[0]].to_list()
    t_wind_speed = df[vardata.loc[vardata["Variables"]=="wind_speed","Data columns"].iloc[0]].to_list()
    t_wind_speed_height = df[vardata.loc[vardata["Variables"]=="wind_speed_height","Data columns"].iloc[0]].to_list()
    t_stomata_resistance = df[vardata.loc[vardata["Variables"]=="stomata_resistance","Data columns"].iloc[0]].to_list()

    #parameters
    latitude = params.loc[params["name"]=="latitude", "value"].iloc[0]
    reference_albedo = params.loc[params["name"]=="reference_albedo", "value"].iloc[0]
    height_nn = params.loc[params["name"]=="height_nn", "value"].iloc[0]
    latent_heat_of_vaporization = params.loc[params["name"]=="latent_heat_of_vaporization", "value"].iloc[0]

    #initialization

    #outputs
    output_names = ["declination","astronomic_daylength","effective_daylength","photoperiodic_daylength","actual_global_radiation","clear_day_radiation","overcast_day_radiation","phot_act_radiation_mean","reference_evapotranspiration"]

    df_out = pd.DataFrame(columns = output_names)
    for i in range(0,len(df.index)-1):
        global_radiation = t_global_radiation[i]
        julian_day = t_julian_day[i]
        sunshine_hours = t_sunshine_hours[i]
        max_air_temperature = t_max_air_temperature[i]
        min_air_temperature = t_min_air_temperature[i]
        relative_humidity = t_relative_humidity[i]
        mean_air_temperature = t_mean_air_temperature[i]
        wind_speed = t_wind_speed[i]
        wind_speed_height = t_wind_speed_height[i]
        stomata_resistance = t_stomata_resistance[i]
        declination,astronomic_daylength,effective_daylength,photoperiodic_daylength,actual_global_radiation,clear_day_radiation,overcast_day_radiation,phot_act_radiation_mean,reference_evapotranspiration= AMEIRefETPlusComponent.model_ameirefetplus(latitude,global_radiation,julian_day,sunshine_hours,reference_albedo,height_nn,max_air_temperature,min_air_temperature,relative_humidity,latent_heat_of_vaporization,mean_air_temperature,wind_speed,wind_speed_height,stomata_resistance)

        df_out.loc[i] = [declination,astronomic_daylength,effective_daylength,photoperiodic_daylength,actual_global_radiation,clear_day_radiation,overcast_day_radiation,phot_act_radiation_mean,reference_evapotranspiration]
    df_out.insert(0, 'date', pd.to_datetime(df.year*10000 + df.month*100 + df.day, format='%Y%m%d'), True)
    df_out.set_index("date", inplace=True)
    df_out.to_csv(out, sep=";")
    return df_out