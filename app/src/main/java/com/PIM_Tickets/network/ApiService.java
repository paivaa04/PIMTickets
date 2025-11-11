package com.PIM_Tickets.network;

import com.PIM_Tickets.dto.LoginDTO;
import com.PIM_Tickets.dto.UsuarioCadastroDTO;

import okhttp3.ResponseBody;
import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.POST;

public interface ApiService {

    @POST("api/Login/cadastrar")
    Call<ResponseBody> cadastrarUsuario(@Body UsuarioCadastroDTO usuario);

    @POST("api/Login")
    Call<ResponseBody> autenticarUsuario(@Body LoginDTO login);

}
