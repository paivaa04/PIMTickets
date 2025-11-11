package com.PIM_Tickets.dto;

import com.google.gson.annotations.SerializedName;

public class LoginDTO {

    @SerializedName("NomeUsuario")
    private String nomeUsuario;

    @SerializedName("Senha")
    private String senha;

    public LoginDTO(String nomeUsuario, String senha) {
        this.nomeUsuario = nomeUsuario;
        this.senha = senha;
    }
}
