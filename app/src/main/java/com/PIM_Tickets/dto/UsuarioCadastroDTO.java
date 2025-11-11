package com.PIM_Tickets.dto;

import com.google.gson.annotations.SerializedName;

// Esta classe é um espelho do UsuarioCadastroDTO do seu projeto de API C#.
public class UsuarioCadastroDTO {

    // @SerializedName garante que o nome do campo no JSON seja exatamente o que a API espera.
    @SerializedName("NomeCompleto")
    private String nomeCompleto;

    @SerializedName("Email")
    private String email;

    @SerializedName("NomeUsuario")
    private String nomeUsuario;

    @SerializedName("Senha")
    private String senha;

    @SerializedName("TipoUsuario")
    private String tipoUsuario;

    public UsuarioCadastroDTO(String nomeCompleto, String email, String nomeUsuario, String senha, String tipoUsuario) {
        this.nomeCompleto = nomeCompleto;
        this.email = email;
        this.nomeUsuario = nomeUsuario;
        this.senha = senha;
        this.tipoUsuario = tipoUsuario;
    }
}
